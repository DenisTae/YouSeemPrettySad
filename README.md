<div align="center">

<img src="img/guts-banner.svg" alt="you seem pretty sad" width="100%"/>

### 💜 jugar ahora → **[denistae.github.io/YouSeemPrettySad](https://denistae.github.io/YouSeemPrettySad/)** 🩷

📄 **documentos:** [GED · evaluación final (Word)](docs/GED_YouSeemPrettySad.docx) · [documento de diseño GDD (PDF)](docs/Documento_de_diseno_YSPS.pdf)

![Unity 6](https://img.shields.io/badge/unity-6-5b1fa8?style=for-the-badge&logo=unity&logoColor=white)
![WebGL](https://img.shields.io/badge/webgl-jugable%20en%20el%20navegador-c13bb0?style=for-the-badge)
![Procedural](https://img.shields.io/badge/100%25-procedural-ff4fa3?style=for-the-badge)
![Audio 8D](https://img.shields.io/badge/audio-8D%20con%20audífonos-7b2cbf?style=for-the-badge)

*proyecto final de game development · un videojuego narrativo con toques de terror psicológico*

<img src="img/guts-separador.svg" width="70%" alt=""/>

</div>

## ✧ liner notes

**Arivelle** siente que su habitación se ha vuelto más pequeña. Hay demasiadas cosas que no consigue ordenar, y no hablamos solo de objetos.

Una noche abre su diario. Cada recuerdo que guardó para no sentirse sola se convierte en un capítulo jugable, y su reflejo, **El Eco**, la acompaña (y la persigue) en todos. Nadie le dijo que recordar iba a doler tanto, pero **tampoco que iba a ser tan bonito**.

> *"¿Y si en vez de esconder lo que pesa, lo abro y lo leo en voz alta?"*

<div align="center"><img src="img/guts-separador.svg" width="55%" alt=""/></div>

## ✧ tracklist

| # | capítulo | género | de qué va |
|:-:|---|---|---|
| 00 | **la habitación** *(prólogo)* | exploración | Explorar el cuarto, leer notas y abrir el diario, que ahora se despliega como un libro de dos páginas. |
| 01 | **LESS** | tablero | Carrera contra El Eco sobre un tablero flotante: dados, bifurcaciones, portales y un rompecabezas de 12 piezas. |
| 02 | **THE CURE** | sigilo | Un hospital a oscuras con linterna: ahuyentar fantasmas y abrir puertas. |
| 03 | **STUPID SONG** | corredor infinito | Correr por una Nueva York nocturna en tres carriles: saltar, agacharse y cambiar de carril. |
| 04 | **CIGARETTE SMOKE** | carrera de autos | Una pista con forma de corazón: esquivar, derrapar y llegar a la meta. |
| 05 | **epílogo** | exploración | Volver al cuarto, ya distinto. |

<div align="center"><sub>cada capítulo tiene su propia canción: larga, desde el coro o la parte más fuerte, con bucle sin corte.</sub></div>

## ✧ lo nuevo en esta versión

- 🎧 **Música real en cada nivel** con mezcla **8D**: con audífonos el sonido se mueve alrededor de la cabeza.
- 💡 **Luces al ritmo.** Las luces de colores y un velo suave pulsan con el pulso (bpm) de la canción que suena.
- 🌫️ **Transiciones limpias.** Al terminar un nivel el volumen baja poco a poco y la canción del siguiente entra en fade-in.
- 📖 **El diario se abre como un libro de verdad.** La tapa gira sobre el lomo, aparecen dos mitades de hojas con renglones y las páginas se voltean. Después se lee una página doble: portadilla a la izquierda e índice con los capítulos a la derecha.
- 🚶 **Final tranquilo.** Cuando Arivelle gana un nivel ya no salta ni levanta las manos: simplemente sigue caminando.
- 🖼️ **Paredes limpias.** En el cuarto solo quedan fotos, sin letras de canciones.

## ✧ controles

| contexto | teclas |
|---|---|
| Exploración (prólogo, nivel 2) | `WASD` mover · mouse mirar · `E` interactuar · `F` linterna · `Shift` correr |
| Nivel 1 (tablero) | clic en el dado o `Espacio` · `←` `→` + `Enter` elegir camino · `V` mapa |
| Nivel 3 (corredor) | `A`/`D` carril · `Espacio` saltar · `Ctrl` agacharse |
| Nivel 4 (carrera) | `W` acelerar · `S` frenar · `A`/`D` girar · `Espacio` derrapar |
| Siempre | `J` registro de recuerdos · `Esc` pausa y ajustes |

## ✧ cómo se siente jugar

1. **Tres vidas por capítulo.** Si se acaban, el capítulo vuelve a empezar.
2. **Registro de recuerdos.** Cada nota que encuentras se guarda y completa la historia.
3. **El Eco cambia en cada nivel:** rival, sombra, voz.
4. **Todo es procedural.** Modelos, escenarios, texturas, efectos y hasta el sonido 8D se generan por código.

<div align="center"><img src="img/guts-separador.svg" width="55%" alt=""/></div>

## ✧ estructura del repositorio

```
.
├── index.html     Página del juego: historia, niveles, personajes, galería, tráiler y autores
├── juego/         Compilación WebGL (Unity 6) y su cargador
├── codigo/        Scripts C# del juego (escenas, niveles, audio, interfaz, herramientas de Editor)
├── img/           Capturas, ilustraciones de escenarios y el arte de este README
├── trailer/       Tráiler del juego (MP4, 61 s)
└── docs/          GED de la evaluación final (Word), documento de diseño y evidencias del Hito 6 (PDF)
```

## ✧ documentos

| documento | formato | descarga |
|---|:-:|---|
| **GED · evaluación final** (GDD, evidencias, hitos y guion de defensa) | Word | [docs/GED_YouSeemPrettySad.docx](docs/GED_YouSeemPrettySad.docx) |
| **Documento de diseño (GDD)** | PDF | [docs/Documento_de_diseno_YSPS.pdf](docs/Documento_de_diseno_YSPS.pdf) |
| Evidencias del Hito 6 | PDF | [docs/Hito6_Evidencias_YSPS.pdf](docs/Hito6_Evidencias_YSPS.pdf) |

En la página web los documentos están solo para descargar.

## ✧ cómo se exportó a la web

1. Unity 6 (6000.6.1f1) con URP, plataforma **WebGL**.
2. Menú `YSPS ▸ Exportar Web (WebGL)`: compresión **Gzip** con `decompressionFallback` (GitHub Pages no envía la cabecera `Content-Encoding` de los archivos comprimidos). Durante la exportación se apagan las sombras de las luces adicionales, que WebGL2 no admite con este pipeline.
3. La página crea el reproductor solo al pulsar **START**, para cargar rápido.

## ✧ probar en local

```bash
python -m http.server 8000
# abrir http://localhost:8000/
```

> Consejo: ponte audífonos, apaga la luz del cuarto y deja que la música haga el resto. 🎧

<div align="center"><img src="img/guts-separador.svg" width="70%" alt=""/></div>

## ✧ credits

- **Denis Medrano Carrasco** · [@DenisTae](https://github.com/DenisTae)
- **Ariana Patzi Gonzales** · [@aritozs673-maker](https://github.com/aritozs673-maker)

<div align="center">

**Unity 6 · C# · URP · WebGL · HTML · CSS · JavaScript · GitHub Pages**

*hecho con mucho corazón roto y mucho brillo* 💜🩷

</div>
