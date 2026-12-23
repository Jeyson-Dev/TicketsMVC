---
name: TicketsMVC
description: Calendario de pared en negro y amarillo para una mesa de ayuda
colors:
  negro: "#1b1b1d"
  amarillo: "#ffd02e"
  fondo: "#ececec"
  papel: "#ffffff"
  linea: "#d2d2d2"
  gris: "#56565c"
  progreso: "#5a4a00"
  alta: "#c4261a"
  media: "#ff9d4d"
  baja: "#b5dfbf"
typography:
  display: { fontFamily: "Rokkitt", fontWeight: 800, fontSize: "4rem", lineHeight: 1, letterSpacing: "-0.02em" }
  title: { fontFamily: "Libre Franklin", fontWeight: 700, fontSize: "1.35rem" }
  body: { fontFamily: "Libre Franklin", fontWeight: 400, fontSize: "1rem", lineHeight: 1.5 }
rounded: { control: "3px", papel: "0" }
---

# Diseño de TicketsMVC

## Idea
Un calendario de pared. Cada ticket lleva su **hoja de calendario** (mes en una banda amarilla, día en números grandes), así se ve desde cuándo espera. Elegido por el usuario, igual que la paleta y las prioridades con color.

## Colores
- **Negro:** menú, botones principales y filtro activo.
- **Amarillo:** banda de las hojas, avisos, etiqueta de rol, y estados al pasar el ratón o recibir el foco. No se usa de adorno.
- **Rojo, naranja y verde:** solo prioridad (Alta, Media, Baja), siempre con su nombre escrito. El rojo también marca errores y eliminar.
- **Cerrado:** la hoja pasa a gris.

## Letras
Rokkitt 800 para títulos de página, marca y números de las hojas. Libre Franklin para todo lo demás. Las dos están en `wwwroot/fonts`.

## Piezas
- **Hoja** (`_Hoja.cshtml`): listado, recientes y detalle. **Hoja de hoy** (`_HojaHoy.cshtml`): Inicio, login, registro y nuevo ticket; se oculta en celular.
- **Filtros** unidos con su cantidad; si no caben pasan a 2 × 2.
- **Campos:** etiqueta encima, borde negro, foco amarillo.
- **Recuadros:** papel blanco sin borde, sombra ni esquinas redondeadas.

## Pantallas
Menú lateral de 220px desde 992px; por debajo, barra superior con botón. La tabla pasa a tarjetas por debajo de 768px.
El contenido va siempre centrado: listado e Inicio usan hasta 1800px; login, registro, nuevo ticket y cuenta son bloques más estrechos. Nunca pegar un bloque estrecho a la izquierda.

## Evitar
Sombras, degradados, esquinas muy redondeadas, etiquetas pequeñas sobre los títulos y color sin significado.
