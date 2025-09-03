using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video; // Essencial para controlar o Video Player
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Garante que este script seja colocado em um objeto que já tenha o ARTrackedImageManager
[RequireComponent(typeof(ARTrackedImageManager))]
public class VideoController : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;

    // Um campo público para arrastarmos nosso prefab VideoScreen no Inspector
    public GameObject videoPrefab;

    // Dicionário para guardar os objetos de vídeo que já foram criados
    private readonly Dictionary<string, GameObject> spawnedVideoObjects = new Dictionary<string, GameObject>();

    void Awake()
    {
        // Pega a referência do ARTrackedImageManager
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        // Se inscreve no evento que avisa quando imagens são detectadas/atualizadas/perdidas
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        // Cancela a inscrição no evento
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    // Método chamado sempre que uma imagem rastreada muda de estado
    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // Itera por todas as imagens que foram detectadas ou atualizadas
        foreach (var trackedImage in eventArgs.updated)
        {
            var imageName = trackedImage.referenceImage.name; // Pega o nome da imagem (ex: "Poster")

            // Se a imagem está sendo rastreada com sucesso
            if (trackedImage.trackingState == TrackingState.Tracking)
            {
                // Se o vídeo para esta imagem ainda não foi criado
                if (!spawnedVideoObjects.ContainsKey(imageName))
                {
                    // Cria uma instância do nosso Prefab de vídeo
                    GameObject videoObject = Instantiate(videoPrefab, trackedImage.transform);
                    // Guarda a referência no dicionário
                    spawnedVideoObjects[imageName] = videoObject;
                }

                // Pega o VideoPlayer do objeto criado e dá play
                var videoPlayer = spawnedVideoObjects[imageName].GetComponent<VideoPlayer>();
                if (!videoPlayer.isPlaying)
                {
                    videoPlayer.Play();
                }

                // Ajusta a escala do nosso plano de vídeo para o tamanho exato do pôster detectado
                spawnedVideoObjects[imageName].transform.localScale = new Vector3(trackedImage.size.x, trackedImage.size.y, 1f);
                spawnedVideoObjects[imageName].SetActive(true); // Garante que o objeto está ativo
            }
            // Se a imagem foi perdida
            else if (spawnedVideoObjects.ContainsKey(imageName))
            {
                // Pausa o vídeo e desativa o objeto
                var videoPlayer = spawnedVideoObjects[imageName].GetComponent<VideoPlayer>();
                videoPlayer.Pause();
                spawnedVideoObjects[imageName].SetActive(false);
            }
        }
    }
}