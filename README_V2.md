# IA Básica - A*

> [!NOTE]
> Esta é unha versión ampliada do README original, elaborada
> despois de recibir os comentarios da corrección da tarefa
> IA Básica - Matemáticas.
>
> Engadín pequenos fragmentos de código e as súas explicacións,
> seguindo as recomendacións do profesor.
>
> Mantense o README.md original sin modificacións. No caso de
> que non se podan ter en conta os cambios realizados despois
> da entrega, deberá valorarse a versión original.

## Modificacións realizadas

- Reducín o tamaño do laberinto de 30x30 a 10x10, mantendo a escala original.
- Axustei a posición e a rotación inicial da cámara.
- A mayores creei un CameraController.cs, para poder mover a cámara e que fose máis cómodo ver os resultados.

## Probas do algoritmo A*

Ó reducir o tamaño do laberinto, resulta máis fácil observar como se van actualizando os costes dos nodos:

- G: coste acumulado desde o nodo de inicio.
- H: coste estimado desde o nodo actual ata o destino.
- F: suma dos costes G e H.

Puiden comprobar como o algoritmo vai seleccionando os nodos con menor coste F ata chegar ó destino.

## CameraController

Para facilitar a visualización dos costes dos nodos, creei un pequeno script para controlar a cámara.

```csharp
transform.position += direction.normalized * moveSpeed * Time.deltaTime;
transform.position += transform.forward * Mouse.current.scroll.ReadValue().y * zoomSpeed;
```

Normalicei o vector de dirección para evitar que a cámara se movese máis rápido en diagonal e utilicei a roda do rato para facer zoom.

Tamén engadín a posibilidad de rotar e inclinar a cámara coas flechas do teclado.

## Resultado

Comprobei o funcionamento do algoritmo A* co novo tamaño do laberinto, observando como se actualizan os costes dos nodos durante a busca.
