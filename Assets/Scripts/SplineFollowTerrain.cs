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

        // Récup les Knots
        Spline spline = splineContainer.Spline;

        for (int i = 0; i < spline.Count; i++)
        {
            knot = spline[i];

            // Raycast vers le bas pour calculer la distance entre le chemin et le monde 
            Vector3 knotPosition = splineContainer.transform.TransformPoint(knot.Position); // sert a prendre la bonne pos monde et pas la locale

            if (Physics.Raycast(knotPosition, Vector3.down, out RaycastHit hit, 100f))
            {
                Vector3 groundLocalPosition = splineContainer.transform.InverseTransformPoint(hit.point); // pt d'impact monde en local 


                knot.Position.y = groundLocalPosition.y + offsetY;
                var p = Quaternion.FromToRotation(Vector3.right, hit.normal); // clamp en degrés

                knot.Rotation = Quaternion.Euler(0, 0, Mathf.Clamp(p.z, -15, 15));
                Debug.Log(Mathf.Clamp(p.z, -15, 15));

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