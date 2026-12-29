using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class RopeGenerator : MonoBehaviour
{
    [SerializeField] Transform endPoint;
    [SerializeField] GeneralObjectPool ropePiecePool;
    [SerializeField] GameObject ropePiecePrefab;
    [Range(0.1f, 10f)]
    [SerializeField] float ropePieceDistance;
    [SerializeField] ROPETYPE ropeType;
    [SerializeField] float ropeMass = 0.01f;

    private float distanceToEndpoint;
    private GameObject lastPieceToPosition;
    const float optimalOffsetAmount = 1.5f;

    private enum ROPETYPE
    {
        DANGLING,
        HAZARD,
        BOTHSIDEFIXED
    }

    private void Start()
    {
        distanceToEndpoint = (endPoint.position - transform.position).magnitude;
        int numberOfPieces = Convert.ToInt32(MathF.Round(distanceToEndpoint / ropePieceDistance, 1, MidpointRounding.AwayFromZero));
        ropePiecePool.poolAmount = numberOfPieces;
        ropePiecePool.CreatePooledObjects();
        GenerateAndConnectPieces(distancePerPiece: ropePieceDistance, distanceToEndpoint: distanceToEndpoint);
    }

    private void GenerateAndConnectPieces(float distancePerPiece, float distanceToEndpoint)
    {
        var currentPiece = gameObject;

        for (int i = 1; i <= ropePiecePool.poolAmount; i++)
        {
            var newRopePiece = ropePiecePool.GetObjectFromPool();
            Vector3 lookDir = (endPoint.position - transform.position).normalized;
            float lookAngle = Vector2.SignedAngle(Vector2.down, lookDir);
            Vector3 newPosition = Vector3.zero;

            newRopePiece.GetComponent<Rigidbody2D>().mass = ropeMass;
            newRopePiece.GetComponent<HingeJoint2D>().enableCollision = false;

            newRopePiece.transform.rotation = Quaternion.Euler(0, 0, lookAngle);
            
            if (currentPiece.transform != transform)
            {
                newPosition = -currentPiece.transform.up * ropePieceDistance + currentPiece.transform.position;
            }
            else
            {
                newPosition = lookDir/optimalOffsetAmount + gameObject.transform.position;
            }

            newRopePiece.transform.position = newPosition;

            if (i == 1 && ropeType != ROPETYPE.HAZARD)
            {
                gameObject.GetComponent<HingeJoint2D>().connectedBody = newRopePiece.GetComponent<Rigidbody2D>();
            }
            else
            {
                newRopePiece.GetComponent<HingeJoint2D>().connectedBody = currentPiece.GetComponent<Rigidbody2D>();
            }

            currentPiece = newRopePiece;
        }

        lastPieceToPosition = currentPiece.gameObject;
        if (ropeType != ROPETYPE.DANGLING)
        {
            endPoint.GetComponent<HingeJoint2D>().connectedBody = lastPieceToPosition.GetComponent<Rigidbody2D>();
            lastPieceToPosition.GetComponent<Collider2D>().isTrigger = true;
        }
    }
}