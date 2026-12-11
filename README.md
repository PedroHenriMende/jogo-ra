# AR Measure

**[Baixar o APK para Android](https://github.com/PedroHenriMende/jogo-ra/releases/download/v1.0.0/AR_Measure_Validacao.apk)** (v1.0.0)

Fita métrica em realidade aumentada feita no Unity. A câmera detecta superfícies, e o aplicativo mede em centímetros a distância entre dois pontos marcados com a mira central.

## Abrir e compilar

1. Adicione esta pasta ao Unity Hub e abra com o Unity 6.3 LTS, versão 6000.3.28f1, usando uma licença ativa.
2. Para Android, instale o módulo Android Build Support com SDK, NDK e OpenJDK pelo Unity Hub.
3. Abra `Assets/Scenes/ARMeasureScene.unity`. Em **File → Build Profiles**, selecione Android. Use **Build And Run** com um dispositivo ARM64 compatível com ARCore.

## Medir

1. Autorize o acesso à câmera e aponte a mira para uma superfície plana até ela indicar que detectou a superfície.
2. Mire no início do trecho e toque na tela. Depois mire no fim e toque novamente.
3. Confira a linha e a distância em centímetros. Para fazer outra medição, toque no botão no canto superior direito.

Para conferir a precisão no aparelho, meça um trecho de comprimento conhecido e compare a leitura com uma régua ou fita métrica.
