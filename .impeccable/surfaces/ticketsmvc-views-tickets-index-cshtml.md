---
version: 1
slug: "ticketsmvc-views-tickets-index-cshtml"
primary_target: "TicketsMVC/Views/Tickets/Index.cshtml"
related_targets: []
---

# TicketsMVC: todas las páginas
Modo: Operate. Público: quien reporta incidencias y el Admin que las atiende. Restricciones: conservar funciones, textos en español, Bootstrap y validación.
Decisiones del usuario: calendario de pared, paleta negro y amarillo, prioridades con color.

## Direction contract
- **THESIS:** Cada ticket tiene su hoja de calendario: la fecha es lo primero que se ve. Rechaza el panel SaaS azul con tarjetas y contadores.
- **OWN-WORLD:** Menú negro #1b1b1d, fondo gris #ececec, papel blanco, banda amarilla #ffd02e; Rokkitt 800 para títulos y números, Libre Franklin para el resto; esquinas casi rectas. Alta roja, Media naranja, Baja verde.
- **STORY:** Se ve qué espera, desde cuándo y qué urge; se abre y se cambia su estado.
- **FIRST VIEWPORT:** Menú lateral de 220px, título grande, botón Nuevo ticket arriba a la derecha, filtros unidos con cantidades, buscador y tabla con la hoja en la primera columna.
- **FORM:** Calendario de pared, posición 7 de la segunda lista, seed:77169b9c55f73c19 (reroll 1), con paleta elegida por el usuario.
- **FINISH:** "unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance"
