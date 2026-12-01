using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Original closed-circuit arcade race. All five racers use the same distance,
// collision, pickup and finish rules; time and lap counters stop when paused.
public sealed class KartRaceManager : MonoBehaviour
{
    public const int Laps = 3;
    const int Segments = 200;
    const float HalfWidth = 6f;
    public enum Power { None, Boost, Shield, Pulse }
    public sealed class Racer
    {
        public string name; public Transform kart; public Humanoid driver;
        public float distance, lateral, speed, boost, shield, stun, hitCooldown, itemCooldown;
        public float finishTime = float.PositiveInfinity;
        public Power power; public bool player;
    }
    sealed class TrackObject { public float distance, lateral, cooldown; public GameObject visual; public bool pickup; }
    readonly List<Racer> racers = new List<Racer>();
    readonly List<TrackObject> objects = new List<TrackObject>();
    readonly Vector3[] points = new Vector3[Segments+1];
    readonly float[] cumulative = new float[Segments+1];
    float length, elapsed; bool started, ended;
    Camera cam; Text status, powerText, ranking; Transform world;
    public IReadOnlyList<Racer> Racers => racers;
    public float TrackLength => length;
    public bool RaceStarted => started;
    public bool RaceEnded => ended;

    void Start()
    {
        world = new GameObject("Circuito_La_Espiral_del_Humo").transform;
        BuildTrack(); BuildRacers(); BuildObjects();
        U.Ambient(new Color(.34f,.29f,.43f), new Color(.12f,.09f,.18f), .0028f);
        var sun = new GameObject("Luna legible").AddComponent<Light>();
        sun.transform.SetParent(world,false); sun.type=LightType.Directional;
        sun.color=new Color(.86f,.88f,1); sun.intensity=1.2f; sun.transform.rotation=Quaternion.Euler(50,30,0);
        cam=U.MakeCamera(new Color(.12f,.09f,.18f),65,450); Fx.Setup(cam,1.1f,.25f);
        var hud=UIManager.I.NewHud();
        status=UIManager.Txt(hud,"",36,Color.white,TextAnchor.UpperLeft,new Vector4(.03f,.86f,.48f,.98f));
        powerText=UIManager.Txt(hud,"",28,Pal.Pink,TextAnchor.LowerCenter,new Vector4(.18f,.03f,.82f,.15f));
        ranking=UIManager.Txt(hud,"",26,Color.white,TextAnchor.UpperRight,new Vector4(.65f,.60f,.97f,.97f));
        AudioManager.I.PlayMusic("l4_cigarette_smoke",.65f,1.2f);
        Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
        PositionCamera(true); StartCoroutine(Countdown());
    }
    void BuildTrack()
    {
        for(int i=0;i<=Segments;i++)
        {
            float a=i*Mathf.PI*2/Segments, r=54+9*Mathf.Sin(a*3);
            points[i]=new Vector3(Mathf.Sin(a)*r, 3+2.5f*Mathf.Sin(a*2),Mathf.Cos(a)*r);
            if(i>0) cumulative[i]=cumulative[i-1]+Vector3.Distance(points[i-1],points[i]);
        }
        length=cumulative[Segments];
        var asphalt=Pal.Lit(new Color(.22f,.18f,.30f),.35f);
        var rail=Pal.Glow(new Color(.68f,.38f,.85f),.7f);
        for(int i=0;i<Segments;i++)
        {
            Vector3 mid=(points[i]+points[i+1])*.5f, forward=(points[i+1]-points[i]).normalized;
            var segment=U.Box(world,mid-Vector3.up*.2f,new Vector3(13,.4f,Vector3.Distance(points[i],points[i+1])+.2f),asphalt);
            segment.transform.rotation=Quaternion.LookRotation(forward);
            foreach(int s in new[]{-1,1})
            {
                var wall=U.Box(segment.transform,new Vector3(s*.49f,1.8f,0),new Vector3(.025f,2.5f,1),rail);
                wall.name="Barrera";
            }
            if(i%8==0)
            {
                var pillar=U.Cyl(world,mid-Vector3.up*9, .6f,16,asphalt,false);
                pillar.name="Pilar suspendido";
            }
            if(i%10==0)
            {
                Vector3 p=mid+Vector3.Cross(Vector3.up,forward)*19+Vector3.up*9;
                var moon=U.Sph(world,p,2.5f,Pal.Glow(Color.Lerp(Pal.Pink,Pal.Lav,i/(float)Segments),.8f),false);
                moon.AddComponent<Floaty>().amp=1.5f;
                var frame=U.Box(world,p+Vector3.up*5,new Vector3(4,.2f,4),rail,false); frame.transform.rotation=Quaternion.Euler(20,i*19,40);
            }
        }
        var gate=U.Empty(world,"Meta",points[0]); gate.transform.rotation=Quaternion.LookRotation(points[1]-points[0]);
        U.Box(gate.transform,new Vector3(-6,3,0),new Vector3(.35f,6,.4f),rail,false);
        U.Box(gate.transform,new Vector3(6,3,0),new Vector3(.35f,6,.4f),rail,false);
        U.Box(gate.transform,new Vector3(0,6,0),new Vector3(12,.4f,.4f),rail,false);
        U.Label(gate.transform,"LA ESPIRAL DEL HUMO · 3 VUELTAS",new Vector3(0,5.3f,0),.55f,Color.white);
    }
    void BuildRacers()
    {
        string[] names={"Arivelle","El Eco","Ceniza","Susurro","La Sombra"};
        Color[] colors={Pal.Pink,new Color(.45f,.23f,.7f),new Color(.2f,.65f,.8f),new Color(.8f,.4f,.16f),new Color(.35f,.7f,.4f)};
        for(int i=0;i<5;i++)
        {
            var kart=U.Empty(world,names[i]+" · Kart",Vector3.zero).transform;
            var material=Pal.Lit(colors[i],.55f); var dark=Pal.Lit(new Color(.055f,.05f,.07f),.3f);
            U.Box(kart,new Vector3(0,.45f,0),new Vector3(1.45f,.35f,2.1f),material,false);
            U.Box(kart,new Vector3(0,.7f,.65f),new Vector3(1.1f,.35f,.75f),material,false);
            U.Box(kart,new Vector3(0,.8f,-.65f),new Vector3(1,.7f,.2f),dark,false);
            for(int side=-1;side<=1;side+=2) for(int axle=-1;axle<=1;axle+=2)
            {
                var wheel=U.Cyl(kart,new Vector3(side*.83f,.34f,axle*.65f),.34f,.25f,dark,false);
                wheel.transform.rotation=Quaternion.Euler(0,0,90);
            }
            var driver=i==0?Humanoid.CreateArivelle(kart,Outfit.Gothic,.7f):Humanoid.CreateEco(kart,.62f);
            // Imported seated clips retain the bind-pose hip height; align hips to the seat.
            driver.transform.localPosition=new Vector3(0,.58f-.88f*driver.body.localScale.y,-.1f); driver.pose=Pose.Drive; driver.hover=false;
            var r=new Racer{name=names[i],kart=kart,driver=driver,player=i==0,distance=-5-(i/2)*3,
                lateral=(i%2==0?-1:1)*2,itemCooldown=3+i};
            racers.Add(r); Place(r);
        }
    }
    void BuildObjects()
    {
        var obstacleMat=Pal.Lit(new Color(.78f,.24f,.4f),.4f);
        var pickupMat=Pal.Glow(new Color(.3f,.85f,1),1);
        for(float d=30;d<length-18;d+=18)
        {
            int index=objects.Count; float lane=(index%3-1)*3.4f;
            var ob=new TrackObject{distance=d,lateral=lane};
            ob.visual=U.Box(world,Vector3.zero,new Vector3(1.7f,1.4f,1.7f),obstacleMat,false);
            ob.visual.name="Obstáculo de ceniza"; SetObjectPosition(ob,.7f); objects.Add(ob);
            var pickup=new TrackObject{distance=d+8,lateral=-lane*.7f,pickup=true};
            pickup.visual=U.Sph(world,Vector3.zero,.6f,pickupMat,false);
            pickup.visual.name="Poder"; SetObjectPosition(pickup,1.2f); objects.Add(pickup);
        }
    }
    void SetObjectPosition(TrackObject o,float height)
    {
        Sample(o.distance,out var p,out var forward);
        o.visual.transform.SetPositionAndRotation(p+Vector3.Cross(Vector3.up,forward).normalized*o.lateral+Vector3.up*height,Quaternion.LookRotation(forward));
    }
    IEnumerator Countdown()
    {
        yield return UIManager.I.TitleCard("NIVEL 4 · CIGARETTE SMOKE","3 vueltas · 4 rivales · Solo gana el primer lugar",3f);
        UIManager.I.Hint("W: acelerar · S: frenar · A/D: dirigir · Espacio: poder",6);
        for(int i=3;i>0;i--) { status.text=i.ToString(); AudioManager.I.Sfx("beep",.8f); yield return U.Wait(1); }
        AudioManager.I.Sfx("go",1); started=true;
    }
    void Update()
    {
        if(!started || ended || Time.timeScale<=0 || UIManager.I.Modal) return;
        if(Inp.Pressed(K.Space)) UsePower(racers[0]);
        UpdateHud();
    }
    void FixedUpdate()
    {
        if(!started || ended || Time.timeScale<=0 || UIManager.I.Modal) return;
        Simulate(Time.fixedDeltaTime, Inp.Move());
    }
    public void Simulate(float dt,Vector2 input)
    {
        if(ended || dt<=0) return;
        elapsed+=dt;
        foreach(var o in objects) { o.cooldown=Mathf.Max(0,o.cooldown-dt); if(o.pickup) o.visual.SetActive(o.cooldown<=0); }
        foreach(var r in racers)
        {
            if(!float.IsPositiveInfinity(r.finishTime)) continue;
            r.boost=Mathf.Max(0,r.boost-dt); r.shield=Mathf.Max(0,r.shield-dt);
            r.stun=Mathf.Max(0,r.stun-dt); r.hitCooldown=Mathf.Max(0,r.hitCooldown-dt); r.itemCooldown-=dt;
            float steer=input.x, throttle=input.y;
            if(!r.player)
            {
                throttle=1; float target=Mathf.Sin(elapsed*.35f+racers.IndexOf(r)*2)*2.8f;
                foreach(var o in objects) if(!o.pickup && ForwardDistance(r.distance,o.distance)<r.speed*1.3f+7)
                    target=o.lateral>0?-2.7f:2.7f;
                steer=Mathf.Clamp((target-r.lateral)*1.5f,-1,1);
                if(r.power!=Power.None && r.itemCooldown<=0) { UsePower(r); r.itemCooldown=4; }
            }
            float max=r.player?25:22.4f+racers.IndexOf(r)*.18f;
            float targetSpeed=throttle>0 ? max : 0;
            if(r.boost>0) targetSpeed=34;
            if(r.stun>0) targetSpeed*=.4f;
            r.speed=Mathf.MoveTowards(r.speed,targetSpeed,(throttle<0?22:throttle>0?9:5)*dt);
            r.lateral=Mathf.Clamp(r.lateral+steer*7.5f*dt*Mathf.Clamp01(r.speed/5),-HalfWidth+1,HalfWidth-1);
            if(Mathf.Abs(r.lateral)>=HalfWidth-1 && Mathf.Abs(steer)>.1f) r.speed=Mathf.Min(r.speed,16);
            float before=r.distance; r.distance+=r.speed*dt;
            foreach(var o in objects)
            {
                // Swept along-track test prevents tunnelling through pickups/obstacles.
                float delta=ForwardDistance(before,o.distance);
                if(delta>r.distance-before+1 || Mathf.Abs(r.lateral-o.lateral)>(o.pickup?1.25f:1.6f)) continue;
                if(o.pickup) { if(o.cooldown<=0 && r.power==Power.None) { r.power=(Power)Random.Range(1,4); o.cooldown=5; if(r.player) AudioManager.I.Sfx("key",.6f); } }
                else Hit(r);
            }
            if(r.distance>=length*Laps)
                r.finishTime=elapsed-dt+(length*Laps-before)/Mathf.Max(r.speed,.01f);
            r.driver.steer=steer; Place(r);
        }
        for(int i=0;i<racers.Count;i++) for(int j=i+1;j<racers.Count;j++)
            if(Vector3.Distance(racers[i].kart.position,racers[j].kart.position)<1.55f)
            { Hit(racers[i]); Hit(racers[j]); }
        Racer winner=null;
        foreach(var r in racers) if(!float.IsPositiveInfinity(r.finishTime) && (winner==null || r.finishTime<winner.finishTime)) winner=r;
        if(winner!=null)
        {
            ended=true; UpdateHud();
            if(winner.player) StartCoroutine(Win());
            else GameController.I.Defeat(winner.name+" llegó primero. Debes ganar las 3 vueltas. Reintenta la carrera.");
        }
    }
    float ForwardDistance(float from,float to) => Mathf.Repeat(to-Mathf.Repeat(from,length),length);
    void Hit(Racer r)
    {
        if(r.hitCooldown>0) return;
        r.hitCooldown=1.1f;
        if(r.shield>0) { r.shield=0; return; }
        r.speed*=.55f; r.stun=1;
        if(r.player) { AudioManager.I.Sfx("hit",.65f); UIManager.I.Damage(); }
    }
    public void UsePower(Racer r)
    {
        switch(r.power)
        {
            case Power.None: return;
            case Power.Boost: r.boost=3; break;
            case Power.Shield: r.shield=7; break;
            case Power.Pulse:
                foreach(var other in racers) if(other!=r && Vector3.Distance(other.kart.position,r.kart.position)<14) Hit(other);
                break;
        }
        if(r.player) AudioManager.I.Sfx("boost",.7f);
        r.power=Power.None;
    }
    void Sample(float distance,out Vector3 pos,out Vector3 forward)
    {
        float d=Mathf.Repeat(distance,length); int index=System.Array.BinarySearch(cumulative,d);
        if(index<0) index=~index-1; index=Mathf.Clamp(index,0,Segments-1);
        float f=(d-cumulative[index])/(cumulative[index+1]-cumulative[index]);
        pos=Vector3.Lerp(points[index],points[index+1],f); forward=(points[index+1]-points[index]).normalized;
    }
    void Place(Racer r)
    {
        Sample(r.distance,out var pos,out var forward);
        r.kart.SetPositionAndRotation(pos+Vector3.Cross(Vector3.up,forward).normalized*r.lateral,Quaternion.LookRotation(forward));
    }
    void UpdateHud()
    {
        var order=new List<Racer>(racers); order.Sort((a,b)=>
            !float.IsPositiveInfinity(a.finishTime) || !float.IsPositiveInfinity(b.finishTime)
                ? a.finishTime.CompareTo(b.finishTime) : b.distance.CompareTo(a.distance));
        var p=racers[0]; int lap=Mathf.Clamp(Mathf.FloorToInt(Mathf.Max(0,p.distance)/length)+1,1,Laps);
        status.text="VUELTA "+lap+" / 3\nPOSICIÓN "+(order.IndexOf(p)+1)+" / 5   ·   "+Mathf.RoundToInt(p.speed*3.6f)+" km/h";
        powerText.text="[ESPACIO] "+(p.power==Power.None?"Busca una esfera de poder":p.power==Power.Boost?"IMPULSO":p.power==Power.Shield?"ESCUDO":"PULSO")+(p.shield>0?" · Escudo activo":"");
        ranking.text="CLASIFICACIÓN\n";
        for(int i=0;i<order.Count;i++) ranking.text+=(i+1)+". "+order[i].name+"\n";
    }
    void LateUpdate() { if(cam && racers.Count>0) PositionCamera(false); }
    void PositionCamera(bool snap)
    {
        var p=racers[0].kart; Vector3 target=p.position-p.forward*8+Vector3.up*4;
        cam.transform.position=snap?target:Vector3.Lerp(cam.transform.position,target,1-Mathf.Exp(-8*Time.deltaTime));
        cam.transform.LookAt(p.position+p.forward*5+Vector3.up);
    }
    IEnumerator Win()
    {
        AudioManager.I.Sfx("done",1); status.text="PRIMER LUGAR · 3 VUELTAS COMPLETADAS";
        yield return U.Wait(2.5f); GameController.I.CompleteChapter();
    }
}
