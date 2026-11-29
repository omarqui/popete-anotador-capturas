# Audio del tráiler

Narración (español e inglés), efectos y música del tráiler, generados en ElevenLabs con una cuenta de pago (2026-11-29). Lo generado con el plan Free no se puede usar en un tráiler comercial, ni siquiera después de mejorar el plan.

- `pista.json`: la línea de tiempo, en segundos del tráiler. Qué voz, efecto y música suena, cuándo y a qué volumen, con los textos de cada línea de voz. Sigue a `ESCENAS` de `montaje/montaje.js`: si cambian los tiempos, hay que moverla.
- `mezclar.mjs`: arma `salida/audio-<lang>.wav` (48 kHz, −16 LUFS, la duración exacta del tráiler). Si ya existe `salida/ficha-<lang>/trailer.mp4`, le cambia el audio sin volver a codificar el video.
- `crudos/`: los audios de ElevenLabs. **No se versionan en este repo** (está en `.gitignore`): los términos de ElevenLabs no permiten publicar los efectos como archivos sueltos, y el repo es público. Viven en el repo privado `omarqui/popete-audio-crudos`, con las indicaciones usadas en su README.

```powershell
cd marketing
git clone https://github.com/omarqui/popete-audio-crudos audio/crudos   # una sola vez
node audio/mezclar.mjs es      # y en; para probar la mezcla basta con esto (segundos)
node montaje/render.mjs es video   # el render completo también toma salida/audio-es.wav
```

## Cómo se ajusta

- **Volúmenes:** el de cada efecto es su pico en dB (el script iguala antes cada archivo a 0 dB de pico); el de la música, una ganancia sobre el archivo. La música baja sola mientras habla la voz (`bajoVoz`, `sidechaincompress`).
- **Sincronía:** los efectos marcados con «segundo X de la toma» van con algo que pasa en la grabación. El segundo del tráiler es `ini + (X − desde) / vel` de su escena en `ESCENAS`. Si se regraban las tomas, hay que comprobarlo (con `node montaje/render.mjs <lang> vista <t>` o mirando los cuadros de `salida/tomas-<lang>`).
- **Una línea de voz nueva:** se genera en ElevenLabs › De texto a voz con la misma voz y el mismo modelo (`crudos/README.md`), se guarda en `crudos/voz-<lang>/`, se agrega a `pista.json` y se sube al repo privado. `mezclar.mjs` avisa si una línea se pisa con la siguiente.
- **Escuchar antes de publicar:** la mezcla se revisa de oído (voz, pronunciación de «Popete», música sin tapar la voz). Las mediciones del script no reemplazan eso.
