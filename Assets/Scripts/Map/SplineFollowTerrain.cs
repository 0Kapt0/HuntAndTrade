using UnityEngine;
using UnityEngine.Splines;

[DefaultExecutionOrder(200)]
public class SplineFollowTerrain : MonoBehaviour
{
    private SplineContainer splineContainer;
    private BezierKnot knot;
    public int index = 0;
    public bool debug = false;

    public float offsetY = 0;

    private void Start()
    {
        splineContainer = GetComponent<SplineContainer>();
        PlaceSplines();
    }

    public void PlaceSplines()
    {
        if (debug)
        {
            float length = SplineUtility.CalculateLength(splineContainer.Spline, splineContainer.transform.localToWorldMatrix);

            Debug.Log("index : " + index + " Longueur de la spline : " + length + " mètres");
        }

        Spline spline = splineContainer.Spline;

        for (int i = 0; i < spline.Count; i++)
        {
            // Récup les Knots
            knot = spline[i];

            Vector3 knotPosition = splineContainer.transform.TransformPoint(knot.Position); // sert a prendre la bonne pos monde et pas la locale

            if (Physics.Raycast(knotPosition, Vector3.down, out RaycastHit hit, 100f))
            {
                Vector3 groundLocalPosition = splineContainer.transform.InverseTransformPoint(hit.point); // pt d'impact monde en local 

                knot.Position.y = groundLocalPosition.y + offsetY; // position ici

                // la rotation ici 
                Vector3 localNormal = splineContainer.transform.InverseTransformDirection(hit.normal);

                // On conserve uniquement les composantes X et Y
                Vector3 normal = Vector3.ProjectOnPlane(localNormal, Vector3.forward).normalized;

                // Calcul de l'angle autour de Z
                float angleZ = Vector3.SignedAngle(Vector3.up, normal, Vector3.forward);

                // Limitation de la rotation
                angleZ = Mathf.Clamp(angleZ, -50f, 50f);

                // Application uniquement sur Z
                knot.Rotation = Quaternion.Euler(0f, 0f, angleZ);

                spline[i] = knot;
            }

            if (debug)
            {
                Debug.Log("index : " + index + knot.Position);
                Debug.DrawRay(knotPosition, Vector3.down * 100f, Color.red, 5f);
            }
        }
    }
}