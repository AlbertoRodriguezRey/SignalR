# ?? Guía de Troubleshooting - Sistema de Notificaciones

## ? Problemas Corregidos

### 1. **NotificationService.cs**
- ? **Problema**: `cancellationToken` se pasaba como parámetro en lugar de como argumento nombrado
- ? **Solución**: Cambiar a `cancellationToken: stoppingToken`
- ? **Agregado**: Delay de 3 segundos al iniciar para dar tiempo a la conexión

### 2. **Notifications.cshtml**
- ? **Problema**: No verificaba si estaba conectado antes de suscribirse
- ? **Solución**: Agregada variable `isConnected` y validación
- ? **Mejora**: Sistema de re-suscripción automática después de reconectar
- ? **Mejora**: Logs detallados en consola del navegador

## ?? Pasos para Probar que Funciona

### Paso 1: Iniciar la aplicación
```bash
# Presiona F5 en Visual Studio
```

### Paso 2: Abrir las Herramientas de Desarrollo
1. En el navegador, presiona `F12`
2. Ve a la pestaña **Console**
3. Deberías ver:
   ```
   Conectado al Hub de Notificaciones - Connection ID: xxxxx
   ```

### Paso 3: Navegar a Notificaciones
1. Ve a `/Notifications`
2. Verifica que el badge de **Estado** muestre `Conectado` (verde)

### Paso 4: Suscribirse a Notificaciones
1. Marca el checkbox **"?? Pedidos"**
2. En la consola deberías ver:
   ```
   Suscrito a: pedidos
   ```
3. Deberías recibir inmediatamente una notificación del sistema:
   ```
   Te has suscrito a notificaciones de tipo: pedidos
   ```

### Paso 5: Esperar Notificaciones Automáticas
- El servidor envía notificaciones cada 5-15 segundos
- Deberías empezar a recibir notificaciones de "pedidos"
- Cada notificación aparecerá:
  - ? En el panel principal (lista de notificaciones)
  - ? Como toast en la esquina inferior derecha
  - ? Con un sonido (beep corto)

### Paso 6: Probar Múltiples Suscripciones
1. Marca **"?? Alertas"**
2. Marca **"?? Sistema"**
3. Deberías recibir notificaciones de todos los tipos seleccionados

### Paso 7: Probar "Todas"
1. Marca **"?? Todas"**
2. Deberías recibir TODAS las notificaciones independientemente del tipo

## ?? Si No Funciona

### Problema 1: Estado "Desconectado"
**Síntomas**: El badge muestra "Desconectado" (rojo)

**Verificar**:
1. Abre la consola del navegador (F12)
2. Busca errores de conexión
3. Verifica que `/notificationHub` esté mapeado en `Program.cs`
4. Verifica que `NotificationService` esté registrado como `HostedService`

**Solución**:
```csharp
// En Program.cs
builder.Services.AddHostedService<NotificationService>();
app.MapHub<NotificationHub>("/notificationHub");
```

### Problema 2: No llegan notificaciones
**Síntomas**: Estado "Conectado" pero no llegan notificaciones

**Verificar en la consola del navegador**:
1. Después de marcar un checkbox, ¿ves `"Suscrito a: ..."` ?
2. ¿Hay errores en rojo?

**Verificar en Visual Studio**:
1. Ve a **View > Output**
2. Selecciona **Debug** en el dropdown
3. Busca:
   ```
   Notificación enviada: [pedidos] Nuevo pedido #1234 recibido
   ```

**Solución**: Si ves las notificaciones en el Output pero no en el navegador:
- Refresca la página (F5)
- Re-marca las suscripciones
- Verifica que el JavaScript no tenga errores

### Problema 3: Error "Cannot send data if the connection is not in the 'Connected' State"
**Causa**: El servicio intenta enviar antes de que haya clientes conectados

**Solución**: Ya está implementada - hay un delay de 3 segundos en `NotificationService.cs`

### Problema 4: Notificaciones duplicadas
**Causa**: Estar suscrito a un tipo específico Y a "todas"

**Comportamiento esperado**: Esto es normal, recibirás la notificación dos veces

**Solución**: Solo marca "Todas" o tipos específicos, no ambos

## ?? Logs Útiles

### En el Navegador (Console - F12)
```javascript
// Al conectar
"Conectado al Hub de Notificaciones - Connection ID: xxxxx"

// Al suscribirse
"Suscrito a: pedidos"

// Al recibir notificación
"Notificación recibida: pedidos Nuevo pedido #1234 recibido info"

// Al re-conectar
"Reconectando..."
"Reconectado - Connection ID: xxxxx"
"Re-suscrito a: pedidos"
```

### En Visual Studio (Output Window)
```
info: SignalR.Services.NotificationService[0]
      Notificación enviada: [pedidos] Nuevo pedido #1234 recibido
```

## ?? Test de Verificación Completa

### Checklist
- [ ] La aplicación compila sin errores
- [ ] Puedo navegar a `/Notifications`
- [ ] El badge de estado muestra "Conectado" (verde)
- [ ] Al marcar un checkbox, veo "Suscrito a: ..." en la consola
- [ ] Recibo una notificación del sistema al suscribirme
- [ ] Después de 5-15 segundos, empiezo a recibir notificaciones automáticas
- [ ] Las notificaciones aparecen en el panel principal
- [ ] Las notificaciones aparecen como toasts
- [ ] Escucho un beep al recibir notificaciones
- [ ] El contador de "Total Recibidas" aumenta
- [ ] El contador de "No Leídas" aumenta
- [ ] Puedo cerrar notificaciones individuales
- [ ] Puedo "Marcar todas como leídas"
- [ ] Puedo "Limpiar todo"

## ?? Optimizaciones Adicionales (Opcional)

### Para producción, considera:

1. **Persistencia**: Guardar notificaciones en base de datos
2. **Escalabilidad**: Usar Azure SignalR Service
3. **Filtros avanzados**: Por usuario, por rol, etc.
4. **Notificaciones push del navegador**: Web Push API
5. **Histórico paginado**: No cargar todas las notificaciones en memoria

## ?? Notas Finales

- El sistema envía notificaciones cada 5-15 segundos (aleatorio)
- Las notificaciones se envían SOLO a usuarios suscritos al tipo correspondiente
- El sistema tiene reconexión automática si se pierde la conexión
- Después de reconectar, automáticamente se re-suscribe a los grupos previos
- Máximo 50 notificaciones se muestran en pantalla (las más antiguas se eliminan)
