using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CarRoutePuzzle.Core;

namespace CarRoutePuzzle.Gameplay
{
    /// <summary>
    /// Animates the vehicle strictly along validated connected road tiles from Start to End,
    /// with smooth acceleration, corner rotation, braking, and particle/audio feedback.
    /// </summary>
    public class CarController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer carRenderer;
        [SerializeField] private ParticleSystem driveParticles;
        [SerializeField] private ParticleSystem celebrationParticles;
        [SerializeField] private float cruiseSpeed = 4.2f;
        [SerializeField] private float turnSpeed = 720f;

        public bool IsDriving { get; private set; }

        private Coroutine _driveRoutine;

        public void PlaceAtStart(Vector3 worldPos, GridDirection facingDir)
        {
            StopDriving();
            transform.position = worldPos;
            transform.rotation = Quaternion.Euler(0f, 0f, RoadConnection.ToAngleDegrees(facingDir));
            transform.localScale = Vector3.one;
            if (carRenderer != null) carRenderer.enabled = true;
        }

        public void StopDriving()
        {
            if (_driveRoutine != null)
            {
                StopCoroutine(_driveRoutine);
                _driveRoutine = null;
            }
            IsDriving = false;
            if (driveParticles != null) driveParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void DriveAlongPath(List<Vector3> worldWaypoints, Action onArrived)
        {
            if (IsDriving || worldWaypoints == null || worldWaypoints.Count < 2)
                return;

            IsDriving = true;
            _driveRoutine = StartCoroutine(DriveRoutine(worldWaypoints, onArrived));
        }

        private IEnumerator DriveRoutine(List<Vector3> waypoints, Action onArrived)
        {
            EventManager.RaiseCarStartedMoving();
            EventManager.RaisePlaySfx(SfxType.CarEngine);

            // Brief anticipation bounce before accelerating
            float preTime = 0f;
            while (preTime < 0.22f)
            {
                preTime += Time.deltaTime;
                float pulse = 1f + Mathf.Sin(preTime / 0.22f * Mathf.PI) * 0.1f;
                transform.localScale = Vector3.one * pulse;
                yield return null;
            }
            transform.localScale = Vector3.one;

            if (driveParticles != null) driveParticles.Play();
            EventManager.RaisePlaySfx(SfxType.CarDrive);

            transform.position = waypoints[0];
            int totalSegments = waypoints.Count - 1;
            float driveSfxTimer = 0f;

            for (int i = 0; i < totalSegments; i++)
            {
                Vector3 from = waypoints[i];
                Vector3 to = waypoints[i + 1];
                Vector3 dir = to - from;
                float segLength = dir.magnitude;
                if (segLength < 0.001f) continue;

                float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngle);

                float traveled = 0f;
                while (traveled < segLength)
                {
                    float progressGlobal = (i + traveled / segLength) / totalSegments;
                    // Smooth acceleration on first 15% and braking on last 15%
                    float speedFactor = 1f;
                    if (progressGlobal < 0.15f)
                        speedFactor = Mathf.Lerp(0.45f, 1.0f, progressGlobal / 0.15f);
                    else if (progressGlobal > 0.85f)
                        speedFactor = Mathf.Lerp(1.0f, 0.4f, (progressGlobal - 0.85f) / 0.15f);

                    float step = cruiseSpeed * speedFactor * Time.deltaTime;
                    traveled = Mathf.Min(segLength, traveled + step);

                    transform.position = Vector3.Lerp(from, to, traveled / segLength);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeed * Time.deltaTime);

                    driveSfxTimer += Time.deltaTime;
                    if (driveSfxTimer >= 0.72f)
                    {
                        driveSfxTimer = 0f;
                        EventManager.RaisePlaySfx(SfxType.CarDrive);
                    }

                    yield return null;
                }

                transform.position = to;
                transform.rotation = targetRot;
            }

            if (driveParticles != null) driveParticles.Stop();
            if (celebrationParticles != null) celebrationParticles.Play();

            // Gentle arrival settle bounce
            float settle = 0f;
            while (settle < 0.18f)
            {
                settle += Time.deltaTime;
                float s = 1f + Mathf.Sin(settle / 0.18f * Mathf.PI) * 0.14f;
                transform.localScale = Vector3.one * s;
                yield return null;
            }
            transform.localScale = Vector3.one;

            IsDriving = false;
            _driveRoutine = null;
            onArrived?.Invoke();
        }
    }
}
