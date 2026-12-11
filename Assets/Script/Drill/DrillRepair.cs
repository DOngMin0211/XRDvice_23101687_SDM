
using UnityEngine;

public class GeneratorRepairZone : MonoBehaviour
{
    [Header("수리할 발전기")]
    public GeneratorRepair generator;

    private void OnTriggerStay(Collider other)
    {
        // 드릴 또는 드릴 자식 Collider에서 스크립트 찾기
        DrillRepairTool drill =
            other.GetComponentInParent<DrillRepairTool>();

        if (drill == null)
            return;

        if (!drill.isDrilling)
            return;

        if (generator == null)
            return;

        if (!generator.IsGeneratorActive ||
            generator.IsGameOver())
            return;

        // 접촉 중인 시간에 비례하여 전력 회복
        generator.RepairGenerator(
            generator.repairAmount * Time.deltaTime
        );
    }
}
