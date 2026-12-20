using UnityEngine;
using static Unity.VisualScripting.Member;

public class FootStepsManager : MonoBehaviour // objet a mettre dans la scene qui pourrait récupérer tout les animaux présents et leur attribuer leurs son automatiquement
{
    static public FootStepsManager instance;

    [Header("General")]
    public FootStepsData[] footStepsDatas;
    public TerrainGeneratorScript terrainGeneratorScript;
    public Collider outpost;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public void InitFootsteps(string folderName)
    {
        foreach (var data in footStepsDatas)
        {
            data.footsteps = Resources.LoadAll<AudioClip>(folderName + data.Surface.ToString());
        }
    }

    public void SurfaceDetection(Vector3 position, AudioSource source)
    {
        if (Physics.Raycast(position, Vector3.down, out RaycastHit hitF, 200f) && hitF.collider == outpost)
        {
            PlayFootstep(source, FootStepsData.SurfaceType.Default);
        }
        else if (Physics.Raycast(position, Vector3.down, out RaycastHit hit, 200f) && hit.collider == terrainGeneratorScript.terrainCollider)
        {
            int textureIndex = GetTerrainTextureIndex(hit.point);

            switch (textureIndex)
            {
                case 0:
                    PlayFootstep(source, FootStepsData.SurfaceType.Meadow);
                    break;
                case 1:
                    PlayFootstep(source, FootStepsData.SurfaceType.ScrubTrail);
                    break;
                case 2:
                    PlayFootstep(source, FootStepsData.SurfaceType.PineEdge);
                    break;
                case 3:
                    PlayFootstep(source, FootStepsData.SurfaceType.Path);
                    break;
                default:
                    break;
            }
        }
    }

    public int GetTerrainTextureIndex(Vector3 position)
    {
        if (terrainGeneratorScript.terrain == null)
            return -1;

        // Position relative au Terrain
        Vector3 terrainPosition = position - terrainGeneratorScript.terrain.transform.position;

        // Normalisation entre 0 et 1
        float x = terrainPosition.x / terrainGeneratorScript.terrain.terrainData.size.x;
        float z = terrainPosition.z / terrainGeneratorScript.terrain.terrainData.size.z;

        // Conversion en coordonnées Alphamap
        int mapX = Mathf.Clamp(Mathf.FloorToInt(x * terrainGeneratorScript.terrain.terrainData.alphamapWidth), 0, terrainGeneratorScript.terrain.terrainData.alphamapWidth - 1);
        int mapZ = Mathf.Clamp(Mathf.FloorToInt(z * terrainGeneratorScript.terrain.terrainData.alphamapHeight), 0, terrainGeneratorScript.terrain.terrainData.alphamapHeight - 1);

        // Récupération des poids des textures
        float[,,] splatmap = terrainGeneratorScript.terrain.terrainData.GetAlphamaps(mapX, mapZ, 1, 1);

        int dominantTexture = 0;
        float maxWeight = 0;

        for (int i = 0; i < terrainGeneratorScript.terrain.terrainData.alphamapLayers; i++)
        {
            float weight = splatmap[0, 0, i];

            if (weight > maxWeight)
            {
                maxWeight = weight;
                dominantTexture = i;
            }
        }

        return dominantTexture;
    }

    public void PlayFootstep(AudioSource source, FootStepsData.SurfaceType surfaceType)
    {
        FootStepsData data = GetFootstepData(source, surfaceType);
        if (data == null || data.Sounds == null || data.Sounds.Length == 0) 
            return;

        AudioClip clip;

        if (data.RandomClips)
        {
            clip = data.Sounds[Random.Range(0, data.Sounds.Length)];
        }
        else
        {
            clip = data.Sounds[0];
        }
        source.PlayOneShot(clip);
    }

    public FootStepsData GetFootstepData(AudioSource source, FootStepsData.SurfaceType surfaceType)
    {
        foreach (FootStepsData data in footStepsDatas)
        {
            if (data.Surface == surfaceType)
            {
                return data;
            }
        }

        return null;
    }

    public void InitAudioSource(AudioSource source)
    {
        foreach (FootStepsData data in footStepsDatas)
        {
            source.volume = data.Volume;
            source.pitch = data.Pitch;
            source.spatialBlend = data.SpatialBlend;
            source.minDistance = data.MinDistance;
            source.maxDistance = data.MaxDistance;
        }
    }
}
