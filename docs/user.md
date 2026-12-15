# Manual de Usuario — Interfaz Web

Guía de uso de **ApiPersonas** desde el navegador (`http://localhost:5099/`).

> **Nota sobre capturas:** guarda las imágenes en `docs/img/` con los nombres indicados o actualiza las rutas de cada sección.

---

## 1. Inicio de Sesión

Al entrar a `http://localhost:5099/`, el sistema redirige a la pantalla de **Inicio de Sesión** (`/auth/login.html`).

> **Nota:** Para poder iniciar sesión debe existir al menos un usuario creado previamente vía `POST /usuario`.

1. Ingresa tu usuario en el campo **NOMBRE DE USUARIO**.
2. Ingresa tu contraseña en el campo **CONTRASEÑA** (puedes pulsar el botón del icono de ojo para mostrarla u ocultarla).
3. Pulsa **Iniciar Sesión**.
   - Si algún campo está vacío o las credenciales son incorrectas, verás una alerta en pantalla sin salir del login.
   - Si las credenciales son válidas, se guarda tu sesión y se te redirige al panel principal.

<!-- Espacio para captura: Pantalla de Inicio de Sesión -->
![Pantalla de inicio de sesión](./img/01-login.png)

---

## 2. Panel Principal y Búsqueda

Al iniciar sesión accedes a **Api Personas — Panel de Administración & Gestor REST** (`/app/index.html`). Si intentas entrar sin sesión activa o tu token expira, volverás automáticamente al login.

En la vista principal encontrarás:
- **Barra superior:** muestra el nombre del usuario activo y el botón **Salir**.
- **Botón Agregar Persona:** abre el formulario para registrar una nueva persona.
- **Buscador (`Buscar por ID o Nombre...`):** filtra la tabla en tiempo real mientras escribes.
- **Tabla de registros:** muestra **ID**, **Nombre**, **Teléfono** y los botones de acción (**Editar** y **Eliminar**).

<!-- Espacio para captura: Panel Principal con tabla y buscador -->
![Panel principal de gestión de personas](./img/02-panel-principal.png)

---

## 3. Agregar una Persona

1. Haz clic en **Agregar Persona**.
2. En el modal **Agregar Nueva Persona**, completa:
   - **Nombre Completo** *(obligatorio)*
   - **Teléfono de Contacto** *(obligatorio en el formulario)*
3. Pulsa **Guardar**. El modal se cerrará y la tabla se actualizará con el nuevo registro.

<!-- Espacio para captura: Modal Agregar Nueva Persona -->
![Modal agregar nueva persona](./img/03-agregar-persona.png)

---

## 4. Editar una Persona

1. En la fila del registro que deseas modificar, haz clic en **Editar**.
2. En el modal **Editar Persona #<id>**, modifica el **Nombre Completo** o **Teléfono de Contacto**.
3. Pulsa **Actualizar** para guardar los cambios y refrescar la tabla.

<!-- Espacio para captura: Modal Editar Persona -->
![Modal editar persona](./img/04-editar-persona.png)

---

## 5. Eliminar una Persona

1. En la fila del registro que deseas borrar, haz clic en **Eliminar**.
2. Confirma la acción en el cuadro de diálogo (`¿Estás seguro de que deseas eliminar la persona #<id>?`).
3. El registro se eliminará y la tabla se actualizará automáticamente.

<!-- Espacio para captura: Confirmación al eliminar persona -->
![Confirmación de eliminación](./img/05-eliminar-persona.png)

---

## 6. Cerrar Sesión

Pulsa el botón **Salir** en la esquina superior derecha para limpiar tu sesión local y regresar a la pantalla de **Inicio de Sesión**.

<!-- Espacio para captura: Botón Salir en barra superior -->
![Cerrar sesión desde la barra superior](./img/06-cerrar-sesion.png)
