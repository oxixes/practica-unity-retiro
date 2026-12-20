# Parque del Buen Retiro

Entorno virtual navegable e interactivo de una parte del Parque del Buen Retiro de Madrid, construido en Unity a partir del plano municipal.

- Build WebGL en https://adrian.quevedo.me/retiro/
- Repositorio en https://github.com/oxixes/practica-unity-retiro
- Esquema del espacio en [PDF](Docs/Esquema_Retiro.pdf) y en [Word](Docs/Esquema_Retiro.docx)

## Espacio y autores

El espacio elegido va desde la calle de Alcalá, donde están las puertas de Hernani y de Lagasca, hasta la orilla sur del Estanque Grande, e incluye los jardines del Templete, de Galicia y Bolivia, de la República Dominicana y de la Sardana. Está acotado con un rectángulo de 372 x 578 m sobre el plano "Jardines del Buen Retiro" del Ayuntamiento de Madrid (2017).

- Adrián Quevedo se ha encargado de programar la locomoción, la interacción y la interfaz.
- Marcos Casado ha hecho los modelos y las texturas del kit modular, los edificios, los monumentos, el mobiliario y la vegetación.
- Jimmy Velasquez ha hecho el esquema sobre el plano, el montaje y la iluminación de la escena, la build, la publicación y la documentación.

## Versión de Unity

Unity 6000.6.12f1 (Unity 6) con URP, Input System y uGUI, publicado para WebGL.

## Locomoción

Se camina en primera persona a velocidad de paseo, con una aceleración suave y sin balanceo de la cámara, porque es la forma natural de recorrer un parque y no marea. Como la zona mide unas 21 ha, también se puede viajar a cualquiera de los 12 lugares con las teclas numéricas o desde el mapa. El viaje se hace con un fundido a negro, de manera que se evita el mareo de un desplazamiento rápido, y se llega mirando al lugar para no perder la orientación.

## Interacción

El verbo elegido es "ver", ya que lo que se hace en un parque lleno de monumentos es contemplarlos. Cuando la retícula apunta a uno de los 12 lugares aparece el aviso para verlo, con su nombre y la distancia. Al pulsar E o hacer clic, la cámara lo encuadra, el lugar se ilumina, suena una campanilla y se abre su ficha, y el rombo azul que lo señalaba se convierte en una esfera verde.

## Interfaz

| Elemento | Qué informa |
|---|---|
| Panel "Estás en" | Lugar y jardín actuales, coordenadas del plano en metros, rumbo y aviso al acercarse al límite de la zona |
| Minimapa | Plano a escala alrededor del visitante, con su orientación y los lugares vistos y por ver |
| Retícula | Pasa de punto a aro cuando hay algo que ver, y el aro es verde si ese lugar ya se ha visto |
| Aviso de la acción | Tecla para ver, nombre del lugar y distancia |
| Ficha del lugar | Nombre, fecha o autor y una descripción breve |
| Lugares vistos | Cuántos se han visto de los 12 y los atajos de teclado |
| Mensajes | Bienvenida, llegada tras un viaje y lugar visto por primera vez |
| Mapa | Plano completo con la lista de lugares, desde la que se puede viajar a cualquiera |
| Inicio y ayuda | Controles y explicación de la interfaz |

## Controles

| Acción | Teclas |
|---|---|
| Caminar | W A S D o flechas arriba y abajo |
| Mirar | Ratón, que se captura al hacer clic, o flechas izquierda y derecha |
| Correr | Mayús izquierda |
| Ver un lugar o cerrar su ficha | E o clic izquierdo (Esc también la cierra) |
| Abrir el mapa | M |
| Elegir un lugar en el mapa | Clic, o flechas arriba y abajo e Intro |
| Viajar a los diez primeros lugares | Del 1 al 9 y el 0 |
| Abrir la ayuda | H |
| Pausar o reanudar las animaciones del entorno | P |
| Empezar el paseo | Clic, Intro o Espacio |
| Soltar el ratón o cerrar el mapa y la ayuda | Esc |

## Organización del proyecto

```
Assets/
  Prefabs/          kit modular, mobiliario, vegetación, edificios y monumentos
  Scenes/           escena Retiro.unity y su terreno, que está en Git LFS
  Scripts/          locomoción, interacción, interfaz y elementos animados
  Layout/           datos del plano que usan la escena y el mapa
  Materials/, Textures/, Fonts/, Plugins/, Settings/
  WebGLTemplates/   página web de la build
Docs/               esquema del espacio
```

La build se genera desde File > Build Profiles con la plataforma WebGL, ya que la plantilla de la página y la compresión están guardadas en los ajustes del proyecto.

## Créditos y licencias

Los modelos, los prefabs, las texturas, los materiales y los sonidos son de elaboración propia. El único asset de terceros es la fuente [Overpass](https://github.com/RedHatOfficial/Overpass), de The Overpass Project Authors, que tiene licencia SIL Open Font License 1.1 y cuyo texto completo está en Assets/Fonts/OFL.txt.

El plano "Jardines del Buen Retiro" es del Ayuntamiento de Madrid (2017) y se usa solo como referencia en el esquema. También se usan los paquetes oficiales Universal Render Pipeline, Input System y uGUI, que tienen la licencia de Unity Companion.
