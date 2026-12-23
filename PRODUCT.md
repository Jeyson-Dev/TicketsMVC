# Product

<!-- impeccable:product-schema 1 -->

> Escrito a partir del código y de lo pedido por el usuario. Lo marcado (inferido) no está confirmado.

## Platform

web

## Users
- **User:** persona que reporta una incidencia y quiere saber si ya la vieron y en qué estado está. (inferido)
- **Admin:** persona de soporte que revisa todos los tickets, decide qué atender primero y cambia estado y prioridad.

## Product Purpose
Mesa de ayuda: reportar incidencias y seguirlas hasta que se cierran. Funciona bien si quien reporta entiende el estado de un vistazo y el Admin sabe qué atender primero. (inferido)

## Positioning
Cada incidencia recibe un número y avanza Abierto → En Progreso → Cerrado. El Admin ve primero lo abierto, lo más urgente y lo que más lleva esperando.

## Operating Context
Oficina, escritorio y también celular. (inferido) Aplicación ASP.NET Core MVC con Identity; interfaz en español.

## Capabilities and Constraints
- Crear, listar, filtrar por estado, buscar por título o número, ver detalle.
- Solo Admin: cambiar estado y prioridad, eliminar, ver quién creó el ticket.
- Prioridades: Baja, Media, Alta. Estados: Abierto, En Progreso, Cerrado.
- No hay comentarios, asignación de responsables, adjuntos ni historial. No simularlos.
- Bootstrap 5 y jQuery validation se conservan para modales, menú y validación.

## Brand Commitments
- Nombre: TicketsMVC. No hay logotipo.
- El usuario rechaza expresamente que parezca un "diseño de IA" genérico.

## Evidence on Hand
Sin testimonios, métricas ni clientes. No inventarlos.

## Product Principles
- Lo urgente y lo que espera se ve primero.
- El estado se entiende sin depender solo del color.
- Controles conocidos: la identidad no estorba a la tarea.

## Accessibility & Inclusion
Contraste AA, uso completo con teclado y lector de pantalla, movimiento reducido.
