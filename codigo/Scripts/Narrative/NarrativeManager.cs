using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Who { Ari, Eco, Narr }

public class NoteData { public string id, title, text, back; public bool photo; }

/// <summary>Diálogos de Arivelle y El Eco, notas de la habitación, registro de recuerdos y transiciones narrativas.</summary>
public class NarrativeManager : MonoBehaviour
{
    public static NarrativeManager I;
    readonly HashSet<string> found = new HashSet<string>();

    // ───────── Notas (textos originales; se revelan de a poco) ─────────
    public static readonly NoteData[] Notes =
    {
        // Notas originales de Arivelle. Cada una está inspirada en el tema de una canción de Olivia Rodrigo (el título aparece como dedicatoria); no se copia ninguna letra.
        N("mirror","Nota del espejo · «pretty isn't pretty»", "Escribí en el cristal con un labial, para recordármelo:\n«bonita» es una meta que se mueve.\n\nCada vez que me acerco, me cambian la medida. Un tono más claro, una talla menos, otra versión de mí que sí vale la pena mirar.\n\nHoy el espejo solo me devuelve cansancio. Y es la primera vez que no lo quiero arreglar." ),
        N("drawer","Papel doblado (cajón) · «enough for you»", "Me fui adaptando por dentro hasta caber en lo que querías: más tranquila, más divertida, menos sensible.\n\nHice la cuenta de todas las veces que cedí. Era una lista larguísima.\n\nY aun así nunca fue suficiente. Quizá el error no estaba en la medida de mi esfuerzo, sino en a quién se lo entregaba." ),
        N("bed","Hoja sobre la cama · «making the bed»", "Hice la cama otra vez, aunque nadie la desordenó.\n\nMe repito que lo arruiné todo y que merezco el lío. Pero las sábanas las tendí yo, y el desorden también lo fui armando yo, de a poquito.\n\nNo puedo culpar al colchón de mis noches sin dormir." ),
        new NoteData{ id="photo",   title="Fotografía anotada · «favorite crime»", photo=true, text="(En la foto, alguien sonríe con la cabeza ladeada. Se parece a mí.)", back="Detrás, con tinta violeta:\n\n«Fui cómplice de lo que me dolió. Lo defendí como si fuera un regalo, y lo llamé amor.\nNo quiero olvidar que pasó. Solamente quiero dejar de vivir ahí.»" },
        N("crumpled","Papel arrugado · «less»", "Me medí contra tanta gente que olvidé cómo se sentía ser suficiente.\n\nLESS. Así se llamaba esa época: menos ruido, menos yo, menos todo.\n\nPedí menos para que nadie se molestara. Nadie me lo agradeció." ),
        N("book","Página 47 (dentro del libro) · «the cure»", "Dicen que algunas heridas se curan solas.\nNadie dijo cuánto tardan, ni qué hacer mientras tanto.\n\nTHE CURE: la pastilla que nunca me dieron, la visita que nunca llegó, el pasillo blanco donde todos tenían prisa menos yo." ),
        N("desk","Nota junto al diario · «the grudge»", "Ensayé tantas veces lo que te diría que el discurso ya me sabe a viejo.\n\nEl rencor pesa más que la herida: la herida se cierra, el rencor se carga.\n\nNo sé si perdonar es soltarte a ti... o dejar de sostenerme a mí con tanta rabia. Abrir el diario es abrir todo esto a la vez." ),
        N("letter","Carta sin terminar · «cigarette smoke»", "Querido tú:\n\nHoy volví a pasar por esa calle de luces rosadas y la canción sonaba otra vez. Me dio vergüenza haber sentido tanto, tan fuerte, tan tonta.\nOlía a humo la noche que me fui. Lo que no supimos apagar se quedó en la ropa, en el pelo, en el coche, y yo—\n\n(la carta se interrumpe aquí)" ),
        N("brutal","Nota de la pared · «brutal»", "Dicen que estos son los mejores años.\nYo solo veo tareas, ruido, expectativas y un reloj que no para.\n\nQué brutal es tener tan pocos años y sentirme ya tan cansada de explicarlo.\n\n(Debajo, en otro color:) pero sigo aquí, y algo cuenta." ),
        N("wrong","Nota de la pared · «what is wrong with me»", "Lista de cosas que podrían estar mal en mí:\n1. Todas.\n2. Respiro demasiado fuerte.\n3. Siento demasiado.\n\nTaché la lista. Escribí abajo: «quizás nada está roto. Quizás solo estoy cansada de cargar tanto a la vez»." ),
        N("lacy","Etiqueta de la caja · «lacy»", "Vi lo que ella tenía y yo no, y lo envolví en palabras bonitas para no llamarlo envidia.\n\nEs una prenda de encaje: delicada y preciosa por fuera, y por dentro aprieta.\n\nGuardé esa ropa en una caja. Todavía no tengo valor para tirarla." ),
        N("jealousy","Nota bajo las flores · «jealousy, jealousy»", "Veo su vida editada y comparo mi vida sin filtro.\n\nNo duele tanto la envidia como la cuenta que llevo: cuántos likes, cuántos amigos, cuánto brillo.\n\nLas flores del tocador son mías. Las compré yo. Voy a empezar por mirarlas." ),
        N("begged","Mensaje sin enviar · «begged»", "Rogué por cosas que ahora me da vergüenza haber querido.\n\nPedir que te quedaras fue lo más pequeño que hice y lo que más me pesa.\n\nEscribí el mensaje tres veces y no lo envié. Dejé el teléfono boca abajo, lejos de mí. Hoy sí puedo." ),
        N("final","Nota final", "Quizás no necesito encontrar todas las respuestas. Quizás solamente necesito seguir adelante." ),
    };
    static NoteData N(string id, string t, string x) => new NoteData { id = id, title = t, text = x };

    public static NoteData Get(string id) { foreach (var n in Notes) if (n != null && n.id == id) return n; return null; }
    public static IEnumerable<NoteData> AllNotes() { foreach (var n in Notes) if (n != null) yield return n; }

    // ───────── Frases del diario (casillas del nivel 1) ─────────
    public static readonly string[] SafePhrases = {
        "«Aquí todavía podía respirar. Nadie me pedía ser más.»",
        "«Una tarde tranquila. Guardé esa sonrisa en el bolsillo, por si acaso.»",
        "«A veces el recuerdo más amable es solo una silla vacía junto a la ventana.»" };
    public static readonly string[] AdvancePhrases = {
        "«Me pedí ser menos para caber en un lugar que nunca fue mío.»",
        "«Aprendí a contar mis defectos en voz baja, como quien reza.»" };
    public static readonly string[] EcoTaunts = {
        "¿De verdad piensas que puedes dejar todo esto atrás?", "¿Y si vuelves a cometer los mismos errores?",
        "Puedes intentar escapar, pero yo siempre estaré aquí.", "No has terminado con tus recuerdos, Arivelle." };

    /// <summary>Lo que dice El Eco, en negro, entre capítulos (i = índice del capítulo que acaba de terminar).</summary>
    public static string[] EcoTransition(int i)
    {
        switch (i)
        {
            case 1: return new[] { "Qué valiente. Abres la puerta... y no sabes lo que hay detrás." };
            case 2: return new[] { "Llegaste a la última casilla. Pero siempre serás un poco menos, ¿no?" };
            case 3: return new[] { "Escapaste del hospital. Las heridas no se curan huyendo, Arivelle." };
            case 4: return new[] { "Corre todo lo que quieras. La canción siempre te encuentra." };
            case 5: return new[] { "Sigues aquí. Eso... no estaba en mis planes." };
            default: return null;
        }
    }

    void Awake()
    {
        if (I != null) { Destroy(this); return; }
        I = this; var s = PlayerPrefs.GetString("ysps_notes", "");
        foreach (var id in s.Split(',')) if (!string.IsNullOrEmpty(id)) found.Add(id);
    }

    public bool Has(string id) => found.Contains(id);
    public int FoundCount => found.Count;
    public void Discover(string id)
    {
        if (found.Add(id)) { PlayerPrefs.SetString("ysps_notes", string.Join(",", found)); PlayerPrefs.Save(); if (UIManager.I) UIManager.I.Hint("Nuevo recuerdo guardado · J para abrir el registro", 3f); }
    }
    public void ResetFound() { found.Clear(); }

    public void ShowNote(string id)
    {
        var n = Get(id); if (n == null) return;
        Discover(id); AudioManager.I.Sfx("paper"); UIManager.I.ShowNote(n);
    }

    /// <summary>Muestra un subtítulo con voz (Arivelle / El Eco / narración) y espera su duración.</summary>
    public IEnumerator Say(Who who, string text, float dur = -1f, bool hide = true)
    {
        UIManager.I.Subtitle(who, text);
        AudioManager.I.Voice(who == Who.Eco, text);
        float d = dur > 0 ? dur : Mathf.Max(2.4f, text.Length * 0.062f);
        yield return U.Wait(d);
        if (hide) UIManager.I.HideSubtitle();
    }
    public void SayAsync(Who who, string text, float dur = -1f) { StartCoroutine(Say(who, text, dur)); }
}
