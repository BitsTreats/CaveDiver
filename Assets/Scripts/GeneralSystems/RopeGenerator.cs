using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RopeGenerator : MonoBehaviour
{
    [SerializeField] Transform endPoint;
    [SerializeField] GeneralObjectPool ropePiecePool;
    [SerializeField] GameObject ropePiecePrefab;
    [SerializeField] float ropePieceDistance;

    private float distanceToEndpoint;
    private GameObject lastPieceToPosition;

    private void Start()
    {
        distanceToEndpoint = (endPoint.position - transform.position).magnitude;
        int numberOfPieces = Convert.ToInt32(MathF.Round(distanceToEndpoint / ropePieceDistance, 1, MidpointRounding.AwayFromZero));
        ropePiecePool.poolAmount = numberOfPieces + 1; // +1 Mert csak akkor lesz pontos a csatlakozás
        ropePiecePool.CreatePooledObjects();
        GenerateAndConnectPieces(distancePerPiece: ropePieceDistance, distanceToEndpoint: distanceToEndpoint);
    }

    private void GenerateAndConnectPieces(float distancePerPiece, float distanceToEndpoint)
    {
        var currentPiece = gameObject.GetComponent<Rigidbody2D>();

        for (int i = 1; i <= ropePiecePool.poolAmount; i++)
        {
            var newRopePiece = ropePiecePool.GetObjectFromPool();
            Vector3 lookDir = (endPoint.position - transform.position).normalized;
            float lookAngle = Vector2.SignedAngle(Vector2.down, lookDir);
            Vector3 newPosition = Vector3.zero;

            newRopePiece.transform.rotation = Quaternion.Euler(0, 0, lookAngle);
            
            if (currentPiece.transform != transform)
            {
                newPosition = -currentPiece.transform.up * ropePieceDistance + currentPiece.transform.position;
            }
            else
            {
                newPosition = gameObject.transform.position;
            }

            newRopePiece.transform.position = newPosition;

            newRopePiece.GetComponent<HingeJoint2D>().connectedBody = currentPiece;
            currentPiece = newRopePiece.GetComponent<Rigidbody2D>();
        }

        lastPieceToPosition = currentPiece.gameObject;
        lastPieceToPosition.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    private void FixedUpdate()
    {
        if (lastPieceToPosition.transform.position != endPoint.position)
        {
            lastPieceToPosition.GetComponent<Rigidbody2D>().MovePosition(endPoint.position);
        }
        else if (lastPieceToPosition.transform.position == endPoint.position && lastPieceToPosition.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Dynamic)
        {
            endPoint.GetComponent<HingeJoint2D>().connectedBody = lastPieceToPosition.GetComponent<Rigidbody2D>();
            lastPieceToPosition.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        }
        else
        {
            return;
        }
    }
}
