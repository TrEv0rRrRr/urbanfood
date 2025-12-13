# Bounded Contexts

## Rider

- Bounded Context: **Logistics**
- Auditable, por ende tiene los atributos `createdAt` y `updatedAt`

### Atributos

- `id` (int, Primary Key, Autogenerado)
- `vehiclePlate` (string, Obligatorio, no vacío)
- `isAvailable` (boolean, Obligatorio)
- `deliveryZone` (enum, Obligatorio).

## Delivery & Customer

- Bounded Context: **Operations**

### Delivery

- Aggregate
- Auditable, por ende tiene los atributos `createdAt` y `updatedAt`

#### Atributos

- id (int, Primary Key, Autogenerado)
- customerId (int, Obligatorio)
- riderId (int, Obligatorio)
- scheduledAt (datetime, Obligatorio)
- state (enum, Obligatorio).

##### DeliveryState enum

| `id` | `deliveryState` |
| ---- | --------------- |
| 0    | PENDING         |
| 1    | SCHEDULED       |

### Customer

- Entity
- No auditable

#### Atributos

- id (int, Primary Key, Autogenerado)
- firstName (string, Obligatorio, no vacío)
- lastName (string, Obligatorio, no vacío)
- deliveryZone (enum, Obligatorio)

##### DeliveryZone enum

| `id` | `deliveryZone` |
| ---- | -------------- |
| 0    | LIMA_NORTE     |
| 1    | LIMA_SUR       |
| 2    | LIMA_ESTE      |
| 3    | LIMA_OESTE     |
| 4    | CALLAO         |

#### Nota

Indica que la información de Customer se debe agregar de forma automática con los datos especificados previamente. Puede optar por implementar un método de tipo findOrCreateCustomer que se invoque durante el proceso de agregar un Delivery, o puede utilizar UseSeeding de Entity Framework Core.

| `id` | `firstName` | `lastName` | `deliveryZone` |
| ---- | ----------- | ---------- | -------------- |
| 1    | Carla       | Rojas      | LIMA_NORTE     |
| 2    | Luis        | Gutiérrez  | LIMA_OESTE     |
| 3    | Ana         | Torres     | CALLAO         |

# Business Rules

## Rider

- [ ] No permite que se registre dos riders con el mismo `vehiclePlate`.
- [ ] Indica que los valores válidos para `vehiclePlate` son tres caracteres alfabéticos en **mayúsculas**, un guión y cuatro dígitos (por ejemplo, **ABC-1234**).
- [ ] Especifica que los riders deben registrarse con el campo `isAvailable` como true o false, y solo los disponibles pueden recibir asignaciones.

## Delivery

- [x] No permite que se registre más de una `delivery` activa para el mismo `customerId`.
- [ ] Indica que la asignación a un rider debe considerar que el rider esté **disponible** (`isAvailable = true`).
- [x] Si el state de un Delivery es **PENDING** deberá indicar en `scheduledAt = null`, en caso sea **SCHEDULED** el valor de `scheduledAt` debe ser poblado de **forma automática** al momento del registro con la fecha y hora actual.

## Relaciones de entidad

- [ ] Especifica que un Rider puede estar referenciado en **uno o muchos** Deliveries, pero un Delivery solo puede referenciar a **un** Rider en particular.
- [x] Especifica que un Delivery puede referenciar a **un** Customer, y **un** Customer **solo puede tener un** Delivery activo a la vez.

# Domain Events

- El pdf no lo dice, lo agregué para practicar :P

## DeliveryScheduledEvent

- Bounded Context: **operations**
- Se dispara cuando un Delivery es creado con estado **SCHEDULED** o cuando cambia de **PENDING** a **SCHEDULED**

### Atributos del Evento

- `deliveryId` (int, Obligatorio) - ID del delivery programado
- `customerId` (int, Obligatorio) - ID del customer asociado
- `riderId` (int, Obligatorio) - ID del rider asignado
- `scheduledAt` (datetime, Obligatorio) - Fecha y hora de programación
- `deliveryZone` (enum, Obligatorio) - Zona de entrega
- `occurredOn` (datetime, Obligatorio) - Fecha y hora en que ocurrió el evento

### Propósito

Este evento permite notificar a otros bounded contexts o servicios cuando un delivery ha sido programado, facilitando:

- Notificaciones al customer sobre su delivery programado
- Actualización del estado de disponibilidad del rider
- Registro en sistemas de auditoría o analytics

# Endpoints

## Riders Endpoint `(/api/v1/riders)`

- Implementar dos operaciones, un `POST` para agregar un rider y un `GET` para consultar un rider por su id
- Los valores del `id` son autogenerados
- Debe retornar un `201` para el `POST`
- Debe retornar un `200` para el `GET`
- Para ambas operaciones se debe incluir en la response el `id` autogenerado y los demás atributos, **menos los de auditoría**.

## Deliveries Endpoint `(/api/v1/riders/{riderId}/deliveries)`

- Implementar una operación `POST`
- Los valores del `id` son autogenerados
- Debe retornar un `201`
- Se debe incluir en la response el `id` autogenerado y los demás atributos, **menos los de auditoría**.
