using UnityEngine;

namespace SurvivorGame.Experience
{
    public class ExperienceGem : MonoBehaviour
    {
        [Header("Gem Settings")]
        public int experienceValue = 1;
        public float attractRadius = 3f;
        public float attractSpeed = 5f;
        public float collectRadius = 0.5f;

        private Transform playerTransform;
        private bool isAttracting = false;
        private Rigidbody2D rb;

        private static GameObject gemPrefab;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            if (playerTransform == null) return;

            float distance = Vector2.Distance(transform.position, playerTransform.position);

            // 开始吸引
            if (distance <= attractRadius)
            {
                isAttracting = true;
            }

            // 移动向玩家
            if (isAttracting)
            {
                Vector2 direction = ((Vector2)playerTransform.position - rb.position).normalized;
                rb.MovePosition(rb.position + direction * attractSpeed * Time.deltaTime);
            }

            // 收集
            if (distance <= collectRadius)
            {
                Collect();
            }
        }

        private void Collect()
        {
            ExperienceSystem.Instance.AddExperience(experienceValue);
            Destroy(gameObject);
        }

        public static void SpawnGem(Vector3 position, int value)
        {
            if (gemPrefab == null)
            {
                gemPrefab = Resources.Load<GameObject>("Prefabs/ExperienceGem");
            }

            if (gemPrefab != null)
            {
                GameObject gem = Instantiate(gemPrefab, position, Quaternion.identity);
                ExperienceGem gemScript = gem.GetComponent<ExperienceGem>();
                if (gemScript != null)
                {
                    gemScript.experienceValue = value;
                }
            }
        }
    }
}