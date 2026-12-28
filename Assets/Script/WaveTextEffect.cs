using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class WaveTextEffect : MonoBehaviour
{
    [SerializeField] private float waveSpeed = 4f;     // velocità dell'onda
    [SerializeField] private float waveHeight = 8f;    // quanto si alzano/abbassano le lettere
    [SerializeField] private float waveFrequency = 0.5f; // distanza dell'onda tra una lettera e l'altra

    private TMP_Text textComponent;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        // aggiorna la mesh del testo prima di spostare i vertici
        textComponent.ForceMeshUpdate();
        TMP_TextInfo textInfo = textComponent.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            // salta gli spazi vuoti o caratteri non visibili
            if (!charInfo.isVisible)
                continue;

            int vertexIndex = charInfo.vertexIndex;
            Vector3[] verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;

            // calcola lo spostamento verticale a onda usando il seno
            float waveOffset = Mathf.Sin(Time.unscaledTime * waveSpeed + i * waveFrequency) * waveHeight;
            Vector3 offset = new Vector3(0, waveOffset, 0);

            // applica lo spostamento a tutti e 4 i vertici della lettera
            verts[vertexIndex + 0] += offset;
            verts[vertexIndex + 1] += offset;
            verts[vertexIndex + 2] += offset;
            verts[vertexIndex + 3] += offset;
        }

        // rimanda le nuove posizioni dei vertici a TextMeshPro per disegnarle
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
            meshInfo.mesh.vertices = meshInfo.vertices;
            textComponent.UpdateGeometry(meshInfo.mesh, i);
        }
    }
}