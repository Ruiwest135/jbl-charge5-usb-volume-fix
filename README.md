# JBL Charge 5 — Controlador de Volumen USB (Windows)

App ligera y **100% open-source** para la bandeja del sistema de Windows que soluciona el famoso **bug del volumen trabado al 100%** al usar un **JBL Charge 5** por cable USB-C en modo servicio (`Zgmicro AUDIO`, audio sin pérdida a **48 kHz / 16-bit PCM**).

## ¿Por qué ocurre este problema?
Al poner el JBL Charge 5 en modo de servicio USB (`Bluetooth + Play/Pause` durante 10–12 segundos conectado con un cable USB-C de datos), Windows lo detecta como **`Zgmicro AUDIO` (`VID_0AC8&PID_9628`)**: un DAC USB nativo a **48 kHz / 16-bit PCM (1,536 kbps)** y latencia casi cero (muy superior al Bluetooth SBC de ~328 kbps).

Sin embargo, el chip `Zgmicro AUDIO` reporta a Windows un rango de volumen de hardware roto (**`0.0 dB` a `+0.39 dB`**), lo que provoca que Windows bloquee la barra de volumen en gris y reproduzca siempre al 100%.

## Qué hace esta aplicación
* **Control de volumen real de 0% a 100% en curva logarítmica (dB):** atenúa el audio en 32-bit flotante dentro del motor de Windows (`ISimpleAudioVolume`) antes de llegar al DAC USB.
* **Tope de seguridad seleccionable:** modo **`Seguro (-12 dB)`** por defecto (recomendado para evitar *clipping* y cuidar woofer/tweeter) o **`Fuerte (-6 dB)`**.
* **Dos modos de uso:**
  * **Sola (sin instalar nada más):** clic izquierdo en el ícono naranja junto al reloj para regular el volumen.
  * **Con FxSound (opcional, gratis):** incluye el preset plano `JBL Original Puro.fac` (todos los efectos en `0` para mantener la firma original de JBL) y se **sincroniza automáticamente con la barra de volumen normal de Windows y las teclas del teclado**.
* **Protección automática al reconectar:** si Windows cambia directo a `Zgmicro AUDIO` o tenías el volumen de la PC alto (>45%), lo limita automáticamente a 35% para evitar sustos.

## Cómo compilarla tú mismo (sin dependencias)
Si prefieres no usar el `.exe` precompilado, revisa `Charge5UsbController.cs` y dale doble clic a `build.bat`: compila el ejecutable en 2 segundos usando el compilador `.NET Framework 4` que ya trae Windows.

## ⚠️ Cómo salir del modo USB y volver a Bluetooth
1. Mantén el Charge 5 **conectado al cable USB-C** (en modo servicio ignora el botón de encendido con batería sola).
2. Mantén presionados **Bluetooth + Play/Pause (▶)** durante **10–15 segundos** hasta que haga un pitido y se apague.
3. Espera unos segundos, presiona **Encendido** normal y desconecta el cable. Vuelve 100% a su modo Bluetooth de fábrica sin perder tus dispositivos emparejados.

---

### 🇬🇧 Quick English Summary
Lightweight, open-source Windows tray utility that fixes the stuck **100% volume bug** when using a **JBL Charge 5** in USB-C Service Mode (`Zgmicro AUDIO`, lossless 48 kHz / 16-bit PCM).
- **Run:** Open `Charge5UsbController.exe` (or inspect `Charge5UsbController.cs` and double-click `build.bat` to compile it yourself with Windows' built-in `.NET` compiler).
- **Features:** Smooth logarithmic 0%–100% dB volume control, selectable speaker-safe ceiling (`-12 dB` / `-6 dB`), works standalone from the tray or auto-syncs with Windows taskbar volume when paired with FxSound (`JBL Original Puro.fac` flat preset included).
- **Exit USB Mode back to Bluetooth:** Keep USB-C plugged in → hold **Bluetooth + Play/Pause** for 10–15s until it beeps and shuts down → press Power normally → unplug.
