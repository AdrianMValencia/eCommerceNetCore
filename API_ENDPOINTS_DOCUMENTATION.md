# 📚 Documentación Completa de Endpoints - eCommerce API

> **Versión:** 1.0  
> **Framework:** .NET 10  
> **Arquitectura:** CQRS (Command Query Responsibility Segregation)  
> **Base de Datos:** PostgreSQL  
> **Patrón de Enrutamiento:** Carter

---

## 📋 Tabla de Contenidos

- [Endpoints de Usuarios](#-endpoints-de-usuarios)
- [Endpoints de Categorías](#-endpoints-de-categorías)
- [Endpoints de Productos](#-endpoints-de-productos)
- [Endpoints de Órdenes](#-endpoints-de-órdenes)
- [Modelos de Datos](#-modelos-de-datos)
- [Enumeraciones](#-enumeraciones)
- [Formato de Respuesta Estándar](#-formato-de-respuesta-estándar)

---

## 👥 Endpoints de Usuarios

### 1. Crear Usuario
Registra un nuevo usuario en el sistema.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `POST` |
| **Ruta** | `/api/users` |
| **Clase Handler** | `CreateUser.CreateUserEndpoint` |
| **Descripción** | Crea un nuevo usuario con validación de datos |

#### Modelo de Request
```typescript
{
  username: string;          // Requerido, nombre de usuario único
  password: string;          // Requerido, contraseña del usuario
  firstname: string;         // Requerido, máximo 50 caracteres
  lastname: string;          // Requerido, máximo 50 caracteres
  email: string;             // Requerido, correo válido
  address?: string;          // Opcional
  cellphone?: string;        // Opcional
  userType: 1 | 2;           // 1=ADMIN, 2=USER
}
```

#### Ejemplo de Request
```json
{
  "username": "juan.developer",
  "password": "SecurePass123!",
  "firstname": "Juan",
  "lastname": "Pérez",
  "email": "juan@example.com",
  "address": "Calle Principal 123, Apt 4B",
  "cellphone": "+1-555-0123",
  "userType": 2
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;             // true si se creó exitosamente
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Se registró correctamente.",
  "errors": null
}
```

#### Ejemplo de Response con Error (400 Bad Request)
```json
{
  "isSuccess": false,
  "data": false,
  "message": "Errores de validación.",
  "errors": [
    {
      "propertyName": "Firstname",
      "errorMessage": "Firstname is required."
    },
    {
      "propertyName": "Email",
      "errorMessage": "Email must be a valid email address."
    }
  ]
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Usuario creado exitosamente |
| `400` | Validación fallida (datos inválidos) |
| `500` | Error del servidor |

---

### 2. Obtener Usuario por ID
Recupera la información de un usuario específico.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/users/{userId:int}` |
| **Clase Handler** | `GetUserById.GetUserByIdEndpoint` |
| **Descripción** | Obtiene los detalles completos de un usuario |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `userId` | `int` | ID único del usuario (debe ser > 0) |

#### Modelo de Response
```typescript
BaseResponse<User> {
  isSuccess: boolean;
  data: {
    userId: number;
    username: string;
    password: string;
    firstname: string | null;
    lastname: string | null;
    email: string;
    address: string | null;
    cellphone: string | null;
    userType: 1 | 2;
    createDate: DateTime;
    updateDate: DateTime;
  };
  message: string;
  errors?: null;
}
```

#### Ejemplo de Request
```
GET /api/users/5
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": {
    "userId": 5,
    "username": "juan.developer",
    "password": "SecurePass123!",
    "firstname": "Juan",
    "lastname": "Pérez",
    "email": "juan@example.com",
    "address": "Calle Principal 123, Apt 4B",
    "cellphone": "+1-555-0123",
    "userType": 2,
    "createDate": "2024-01-15T10:30:00Z",
    "updateDate": "2024-01-15T10:30:00Z"
  },
  "message": "Usuario encontrado.",
  "errors": null
}
```

#### Ejemplo de Response No Encontrado (200 OK)
```json
{
  "isSuccess": true,
  "data": null,
  "message": "Usuario no encontrado.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Usuario encontrado o no existe |
| `400` | ID inválido |
| `500` | Error del servidor |

---

### 3. Obtener Usuario por Email
Busca un usuario usando su correo electrónico.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/users/by-email/{email}` |
| **Clase Handler** | `GetUserByEmail.GetUserByEmailEndpoint` |
| **Descripción** | Obtiene un usuario por su dirección de correo |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `email` | `string` | Dirección de correo válida |

#### Modelo de Response
```typescript
BaseResponse<User | null> {
  isSuccess: boolean;
  data: User | null;
  message: string;
  errors?: null;
}
```

#### Ejemplo de Request
```
GET /api/users/by-email/juan@example.com
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": {
    "userId": 5,
    "username": "juan.developer",
    "password": "SecurePass123!",
    "firstname": "Juan",
    "lastname": "Pérez",
    "email": "juan@example.com",
    "address": "Calle Principal 123, Apt 4B",
    "cellphone": "+1-555-0123",
    "userType": 2,
    "createDate": "2024-01-15T10:30:00Z",
    "updateDate": "2024-01-15T10:30:00Z"
  },
  "message": "Usuario encontrado.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Usuario encontrado o no existe |
| `400` | Email inválido |
| `500` | Error del servidor |

---

## 📂 Endpoints de Categorías

### 1. Crear Categoría
Crea una nueva categoría de productos.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `POST` |
| **Ruta** | `/api/categories` |
| **Clase Handler** | `CreateCategory.CreateCategoryEndpoint` |
| **Descripción** | Registra una nueva categoría |

#### Modelo de Request
```typescript
{
  name: string;              // Requerido, máximo 100 caracteres
}
```

#### Ejemplo de Request
```json
{
  "name": "Electrónica"
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Se registró correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Categoría creada exitosamente |
| `400` | Validación fallida |
| `500` | Error del servidor |

---

### 2. Obtener Todas las Categorías
Recupera la lista completa de categorías.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/categories` |
| **Clase Handler** | `GetAllCategories.GetAllCategoriesEndpoint` |
| **Descripción** | Obtiene todas las categorías disponibles |

#### Modelo de Response
```typescript
BaseResponse<Category[]> {
  isSuccess: boolean;
  data: Category[];
  message: string;
  errors?: null;
}
```

#### Estructura de Category
```typescript
{
  id: number;
  name: string;
  createDate: DateTime;
  updateDate: DateTime;
}
```

#### Ejemplo de Request
```
GET /api/categories
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": 1,
      "name": "Electrónica",
      "createDate": "2024-01-10T08:15:00Z",
      "updateDate": "2024-01-10T08:15:00Z"
    },
    {
      "id": 2,
      "name": "Ropa",
      "createDate": "2024-01-10T08:20:00Z",
      "updateDate": "2024-01-10T08:20:00Z"
    },
    {
      "id": 3,
      "name": "Libros",
      "createDate": "2024-01-10T08:25:00Z",
      "updateDate": "2024-01-10T08:25:00Z"
    }
  ],
  "message": "Categorías obtenidas correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Categorías obtenidas exitosamente |
| `500` | Error del servidor |

---

### 3. Obtener Categoría por ID
Recupera una categoría específica.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/categories/{id:int}` |
| **Clase Handler** | `GetByIdCategory.GetByIdCategoryEndpoint` |
| **Descripción** | Obtiene los detalles de una categoría |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único de la categoría (debe ser > 0) |

#### Modelo de Response
```typescript
BaseResponse<Category | null> {
  isSuccess: boolean;
  data: Category | null;
  message: string;
  errors?: null;
}
```

#### Ejemplo de Request
```
GET /api/categories/1
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": {
    "id": 1,
    "name": "Electrónica",
    "createDate": "2024-01-10T08:15:00Z",
    "updateDate": "2024-01-10T08:15:00Z"
  },
  "message": "Categoría encontrada.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Categoría encontrada o no existe |
| `400` | ID inválido |
| `500` | Error del servidor |

---

### 4. Actualizar Categoría
Modifica una categoría existente.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `PUT` |
| **Ruta** | `/api/categories/{id:int}` |
| **Clase Handler** | `UpdateCategory.UpdateCategoryEndpoint` |
| **Descripción** | Actualiza los datos de una categoría |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único de la categoría (debe ser > 0) |

#### Modelo de Request
```typescript
{
  name: string;              // Requerido, máximo 100 caracteres
}
```

#### Ejemplo de Request
```
PUT /api/categories/1
```
```json
{
  "name": "Electrónica y Gadgets"
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Se actualizó correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Categoría actualizada exitosamente |
| `400` | Validación fallida o categoría no encontrada |
| `500` | Error del servidor |

---

### 5. Eliminar Categoría
Elimina una categoría del sistema.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `DELETE` |
| **Ruta** | `/api/categories/{id:int}` |
| **Clase Handler** | `DeleteCategory.DeleteCategoryEndpoint` |
| **Descripción** | Elimina una categoría |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único de la categoría (debe ser > 0) |

#### Ejemplo de Request
```
DELETE /api/categories/1
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: null;
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Se eliminó correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Categoría eliminada exitosamente |
| `400` | ID inválido o categoría no encontrada |
| `500` | Error del servidor |

---

## 🛍️ Endpoints de Productos

### 1. Crear Producto
Registra un nuevo producto en el sistema.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `POST` |
| **Ruta** | `/api/products` |
| **Clase Handler** | `CreateProduct.CreateProductEndpoint` |
| **Descripción** | Crea un nuevo producto con validación |

#### Modelo de Request
```typescript
{
  name: string;              // Requerido, máximo 150 caracteres
  code: string;              // Requerido, máximo 50 caracteres
  description?: string;      // Opcional
  urlImage?: string;         // Opcional, URL de imagen
  price: number;             // Requerido, debe ser > 0
  userId: number;            // Requerido, ID del vendedor (debe ser > 0)
  categoryId: number;        // Requerido, ID de categoría (debe ser > 0)
}
```

#### Ejemplo de Request
```json
{
  "name": "Laptop HP Pavilion 15",
  "code": "HP-PAV-15-001",
  "description": "Laptop de 15 pulgadas con procesador Intel i5, 8GB RAM, 256GB SSD",
  "urlImage": "https://example.com/images/hp-pavilion-15.jpg",
  "price": 599.99,
  "userId": 2,
  "categoryId": 1
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Se registró correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Producto creado exitosamente |
| `400` | Validación fallida |
| `500` | Error del servidor |

---

### 2. Obtener Todos los Productos
Recupera la lista completa de productos.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/products` |
| **Clase Handler** | `GetAllProducts.GetAllProductsEndpoint` |
| **Descripción** | Obtiene todos los productos disponibles |

#### Modelo de Response
```typescript
BaseResponse<Product[]> {
  isSuccess: boolean;
  data: Product[];
  message: string;
  errors?: null;
}
```

#### Estructura de Product
```typescript
{
  id: number;
  name: string;
  code: string;
  description?: string;
  urlImage?: string;
  price: number;
  createdDate: DateTime;
  updatedDate: DateTime;
  userId: number;
  categoryId: number;
}
```

#### Ejemplo de Request
```
GET /api/products
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": 1,
      "name": "Laptop HP Pavilion 15",
      "code": "HP-PAV-15-001",
      "description": "Laptop de 15 pulgadas con procesador Intel i5",
      "urlImage": "https://example.com/images/hp-pavilion-15.jpg",
      "price": 599.99,
      "createdDate": "2024-01-12T14:30:00Z",
      "updatedDate": "2024-01-12T14:30:00Z",
      "userId": 2,
      "categoryId": 1
    },
    {
      "id": 2,
      "name": "Monitor Samsung 27\"",
      "code": "SAM-MON-27-001",
      "description": "Monitor 4K UltraHD 27 pulgadas",
      "urlImage": "https://example.com/images/samsung-27.jpg",
      "price": 349.99,
      "createdDate": "2024-01-12T15:00:00Z",
      "updatedDate": "2024-01-12T15:00:00Z",
      "userId": 2,
      "categoryId": 1
    }
  ],
  "message": "Productos obtenidos correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Productos obtenidos exitosamente |
| `500` | Error del servidor |

---

### 3. Obtener Producto por ID
Recupera un producto específico.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/products/{id:int}` |
| **Clase Handler** | `GetByIdProduct.GetByIdProductEndpoint` |
| **Descripción** | Obtiene los detalles completos de un producto |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único del producto (debe ser > 0) |

#### Modelo de Response
```typescript
BaseResponse<Product | null> {
  isSuccess: boolean;
  data: Product | null;
  message: string;
  errors?: null;
}
```

#### Ejemplo de Request
```
GET /api/products/1
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": {
    "id": 1,
    "name": "Laptop HP Pavilion 15",
    "code": "HP-PAV-15-001",
    "description": "Laptop de 15 pulgadas con procesador Intel i5, 8GB RAM, 256GB SSD",
    "urlImage": "https://example.com/images/hp-pavilion-15.jpg",
    "price": 599.99,
    "createdDate": "2024-01-12T14:30:00Z",
    "updatedDate": "2024-01-12T14:30:00Z",
    "userId": 2,
    "categoryId": 1
  },
  "message": "Producto encontrado.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Producto encontrado o no existe |
| `400` | ID inválido |
| `500` | Error del servidor |

---

### 4. Actualizar Producto
Modifica un producto existente.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `PUT` |
| **Ruta** | `/api/products/{id:int}` |
| **Clase Handler** | `UpdateProduct.UpdateProductEndpoint` |
| **Descripción** | Actualiza los datos de un producto |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único del producto (debe ser > 0) |

#### Modelo de Request
```typescript
{
  name: string;              // Requerido, máximo 150 caracteres
  code: string;              // Requerido, máximo 50 caracteres
  description?: string;      // Opcional
  urlImage?: string;         // Opcional
  price: number;             // Requerido, debe ser > 0
  userId: number;            // Requerido, debe ser > 0
  categoryId: number;        // Requerido, debe ser > 0
}
```

#### Ejemplo de Request
```
PUT /api/products/1
```
```json
{
  "name": "Laptop HP Pavilion 15 - Edición 2024",
  "code": "HP-PAV-15-001",
  "description": "Laptop de 15 pulgadas con procesador Intel i7, 16GB RAM, 512GB SSD",
  "urlImage": "https://example.com/images/hp-pavilion-15-2024.jpg",
  "price": 799.99,
  "userId": 2,
  "categoryId": 1
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Se actualizó correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Producto actualizado exitosamente |
| `400` | Validación fallida o producto no encontrado |
| `500` | Error del servidor |

---

### 5. Eliminar Producto
Elimina un producto del sistema.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `DELETE` |
| **Ruta** | `/api/products/{id:int}` |
| **Clase Handler** | `DeleteProduct.DeleteProductEndpoint` |
| **Descripción** | Elimina un producto |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único del producto (debe ser > 0) |

#### Ejemplo de Request
```
DELETE /api/products/1
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: null;
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Se eliminó correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Producto eliminado exitosamente |
| `400` | ID inválido o producto no encontrado |
| `500` | Error del servidor |

---

## 📦 Endpoints de Órdenes

### 1. Crear Orden
Crea una nueva orden con múltiples detalles de productos.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `POST` |
| **Ruta** | `/api/orders` |
| **Clase Handler** | `CreateOrder.CreateOrderEndpoint` |
| **Descripción** | Crea una nueva orden con detalles de productos |

#### Modelo de Request
```typescript
{
  userId: number;            // Requerido, ID del comprador
  orderDetails: [
    {
      productId: number;     // Requerido
      quantity: number;      // Requerido
      price: number;         // Requerido, precio unitario
    }
  ]
}
```

#### Ejemplo de Request
```json
{
  "userId": 3,
  "orderDetails": [
    {
      "productId": 1,
      "quantity": 1,
      "price": 599.99
    },
    {
      "productId": 2,
      "quantity": 2,
      "price": 349.99
    }
  ]
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Orden creada correctamente.",
  "errors": null
}
```

#### Cálculo de Total
El total se calcula automáticamente: `Σ(quantity × price)` para cada detalle

**En el ejemplo anterior:**
- Producto 1: 1 × 599.99 = 599.99
- Producto 2: 2 × 349.99 = 699.98
- **Total: 1,299.97**

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Orden creada exitosamente |
| `400` | Validación fallida |
| `500` | Error del servidor |

---

### 2. Obtener Todas las Órdenes
Recupera la lista completa de órdenes.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/orders` |
| **Clase Handler** | `GetAllOrders.GetAllOrdersEndpoint` |
| **Descripción** | Obtiene todas las órdenes del sistema |

#### Modelo de Response
```typescript
BaseResponse<Order[]> {
  isSuccess: boolean;
  data: Order[];
  message: string;
  errors?: null;
}
```

#### Estructura de Order
```typescript
{
  id: number;
  orderDate: DateTime;
  orderState: "Confirmed" | "Cancelled";
  userId: number;
  total: number;
}
```

#### Ejemplo de Request
```
GET /api/orders
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": 1,
      "orderDate": "2024-01-20T10:30:00Z",
      "orderState": "Confirmed",
      "userId": 3,
      "total": 1299.97
    },
    {
      "id": 2,
      "orderDate": "2024-01-20T11:15:00Z",
      "orderState": "Confirmed",
      "userId": 4,
      "total": 599.99
    }
  ],
  "message": "Órdenes obtenidas correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Órdenes obtenidas exitosamente |
| `500` | Error del servidor |

---

### 3. Obtener Orden por ID
Recupera una orden específica.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `GET` |
| **Ruta** | `/api/orders/{id:int}` |
| **Clase Handler** | `GetByIdOrder.GetByIdOrderEndpoint` |
| **Descripción** | Obtiene los detalles de una orden |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único de la orden (debe ser > 0) |

#### Modelo de Response
```typescript
BaseResponse<Order | null> {
  isSuccess: boolean;
  data: Order | null;
  message: string;
  errors?: null;
}
```

#### Ejemplo de Request
```
GET /api/orders/1
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": {
    "id": 1,
    "orderDate": "2024-01-20T10:30:00Z",
    "orderState": "Confirmed",
    "userId": 3,
    "total": 1299.97
  },
  "message": "Orden obtenida correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Orden encontrada o no existe |
| `400` | ID inválido |
| `500` | Error del servidor |

---

### 4. Actualizar Orden
Modifica los detalles de una orden existente.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `PUT` |
| **Ruta** | `/api/orders/{id:int}` |
| **Clase Handler** | `UpdateOrder.UpdateOrderEndpoint` |
| **Descripción** | Actualiza los detalles de una orden |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único de la orden (debe ser > 0) |

#### Modelo de Request
```typescript
{
  orderDetails: [
    {
      orderDetailId: number;  // Requerido, ID del detalle a actualizar
      productId: number;      // Requerido
      quantity: number;       // Requerido
      price: number;          // Requerido, precio unitario
    }
  ]
}
```

#### Ejemplo de Request
```
PUT /api/orders/1
```
```json
{
  "orderDetails": [
    {
      "orderDetailId": 1,
      "productId": 1,
      "quantity": 2,
      "price": 599.99
    }
  ]
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Orden actualizada correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Orden actualizada exitosamente |
| `400` | Validación fallida o orden no encontrada |
| `500` | Error del servidor |

---

### 5. Actualizar Estado de Orden
Cambia el estado de una orden (Confirmada/Cancelada).

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `PUT` |
| **Ruta** | `/api/orders/{id:int}/state` |
| **Clase Handler** | `UpdateOrderState.UpdateOrderStateEndpoint` |
| **Descripción** | Actualiza el estado de la orden |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único de la orden (debe ser > 0) |

#### Modelo de Request
```typescript
{
  orderState: 0 | 1;         // 0 = Cancelled, 1 = Confirmed
}
```

#### Ejemplo de Request
```
PUT /api/orders/1/state
```
```json
{
  "orderState": 0
}
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: BaseError[];
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Estado de la orden actualizado correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Estado actualizado exitosamente |
| `400` | Orden no encontrada o estado inválido |
| `500` | Error del servidor |

---

### 6. Eliminar Orden
Elimina una orden del sistema.

| Propiedad | Valor |
|-----------|-------|
| **Método HTTP** | `DELETE` |
| **Ruta** | `/api/orders/{id:int}` |
| **Clase Handler** | `DeleteOrder.DeleteOrderEndpoint` |
| **Descripción** | Elimina una orden |

#### Route Parameters
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `id` | `int` | ID único de la orden (debe ser > 0) |

#### Ejemplo de Request
```
DELETE /api/orders/1
```

#### Modelo de Response
```typescript
BaseResponse<boolean> {
  isSuccess: boolean;
  data: boolean;
  message: string;
  errors?: null;
}
```

#### Ejemplo de Response Exitoso (200 OK)
```json
{
  "isSuccess": true,
  "data": true,
  "message": "Orden eliminada correctamente.",
  "errors": null
}
```

#### Códigos HTTP Posibles
| Código | Descripción |
|--------|-------------|
| `200` | Orden eliminada exitosamente |
| `400` | ID inválido u orden no encontrada |
| `500` | Error del servidor |

---

## 📊 Modelos de Datos

### User (Usuario)
```typescript
interface User {
  userId: number;
  username: string;
  password: string;
  firstname: string | null;
  lastname: string | null;
  email: string;
  address: string | null;
  cellphone: string | null;
  userType: UserType;
  createDate: DateTime;
  updateDate: DateTime;
}
```

### Category (Categoría)
```typescript
interface Category {
  id: number;
  name: string;
  createDate: DateTime;
  updateDate: DateTime;
}
```

### Product (Producto)
```typescript
interface Product {
  id: number;
  name: string;
  code: string;
  description: string | null;
  urlImage: string | null;
  price: number;
  createdDate: DateTime;
  updatedDate: DateTime;
  userId: number;
  categoryId: number;
}
```

### Order (Orden)
```typescript
interface Order {
  id: number;
  orderDate: DateTime;
  orderState: OrderState;
  userId: number;
  total: number;
}
```

### OrderDetail (Detalle de Orden)
```typescript
interface OrderDetail {
  id: number;
  quantity: number;
  price: number;
  productId: number;
  orderId: number;
}
```

### BaseError (Error Base)
```typescript
interface BaseError {
  propertyName: string;
  errorMessage: string;
}
```

---

## 📌 Enumeraciones

### UserType
```typescript
enum UserType {
  ADMIN = 1,
  USER = 2
}
```

### OrderState
```typescript
enum OrderState {
  Cancelled = 0,
  Confirmed = 1
}
```

---

## 📨 Formato de Respuesta Estándar

Todos los endpoints devuelven una respuesta estandarizada usando `BaseResponse<T>`:

```typescript
interface BaseResponse<T> {
  isSuccess: boolean;        // ✅ true si la operación fue exitosa
  data?: T;                  // 📦 Los datos devueltos (tipo genérico)
  message: string;           // 📝 Mensaje descriptivo
  errors?: BaseError[];      // ❌ Array de errores de validación
}
```

### Ejemplo de Respuesta Exitosa
```json
{
  "isSuccess": true,
  "data": { "id": 1, "name": "Categoría" },
  "message": "Operación exitosa",
  "errors": null
}
```

### Ejemplo de Respuesta con Error de Validación
```json
{
  "isSuccess": false,
  "data": null,
  "message": "Errores de validación",
  "errors": [
    {
      "propertyName": "Email",
      "errorMessage": "Email must be a valid email address."
    },
    {
      "propertyName": "Price",
      "errorMessage": "Price must be greater than 0."
    }
  ]
}
```

### Ejemplo de Respuesta con Error del Servidor
```json
{
  "isSuccess": false,
  "data": null,
  "message": "Ocurrió un error al procesar la solicitud. Connection refused",
  "errors": null
}
```

---

## 🔗 Resumen de Endpoints

| Módulo | Método | Ruta | Descripción |
|--------|--------|------|-------------|
| **Usuarios** | POST | `/api/users` | Crear usuario |
| | GET | `/api/users/{userId:int}` | Obtener usuario por ID |
| | GET | `/api/users/by-email/{email}` | Obtener usuario por email |
| **Categorías** | POST | `/api/categories` | Crear categoría |
| | GET | `/api/categories` | Obtener todas las categorías |
| | GET | `/api/categories/{id:int}` | Obtener categoría por ID |
| | PUT | `/api/categories/{id:int}` | Actualizar categoría |
| | DELETE | `/api/categories/{id:int}` | Eliminar categoría |
| **Productos** | POST | `/api/products` | Crear producto |
| | GET | `/api/products` | Obtener todos los productos |
| | GET | `/api/products/{id:int}` | Obtener producto por ID |
| | PUT | `/api/products/{id:int}` | Actualizar producto |
| | DELETE | `/api/products/{id:int}` | Eliminar producto |
| **Órdenes** | POST | `/api/orders` | Crear orden |
| | GET | `/api/orders` | Obtener todas las órdenes |
| | GET | `/api/orders/{id:int}` | Obtener orden por ID |
| | PUT | `/api/orders/{id:int}` | Actualizar orden |
| | PUT | `/api/orders/{id:int}/state` | Actualizar estado de orden |
| | DELETE | `/api/orders/{id:int}` | Eliminar orden |

---

## 💡 Notas Importantes para Angular

1. **URL Base:** Asegúrate de configurar la URL base correcta de tu API en Angular
2. **CORS:** Verifica que CORS esté configurado correctamente en el backend para permitir peticiones desde Angular
3. **Manejo de Errores:** Siempre verifica `isSuccess` antes de usar `data`
4. **Tipos TypeScript:** Crea interfaces TypeScript basadas en los modelos descritos
5. **Interceptores:** Considera usar HttpInterceptor para manejar tokens de autenticación
6. **Validación:** El backend valida los datos, pero es recomendable validar también en el frontend

---

**Última actualización:** Enero 2024  
**Versión API:** 1.0  
**Estado:** ✅ Documentación Completa
