using UnityEditor;
using UnityEngine;

namespace CUBE.EditorTools
{
    /// <summary>
    /// <c>Assets/04.Audio/</c> 임포트 규칙. 28초 환경음 루프는 스트리밍(메모리에 통째로 풀지 않음),
    /// 짧은 발소리·점프·착지음은 모노로 로드 시 해제(재생 지연 없음).
    /// </summary>
    public sealed class AudioImportRules : AssetPostprocessor
    {
        private const string Root = "Assets/04.Audio/";
        private const string AmbienceFolder = "Assets/04.Audio/Resources/Audio/Ambience/";

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Root))
            {
                return;
            }

            var importer = (AudioImporter)assetImporter;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            if (assetPath.StartsWith(AmbienceFolder))
            {
                settings.loadType = AudioClipLoadType.Streaming;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.6f;
                importer.forceToMono = false;
            }
            else
            {
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.ADPCM;
                importer.forceToMono = true;
            }

            importer.defaultSampleSettings = settings;
        }
    }
}
