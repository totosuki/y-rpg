using UnityEngine;
using Fungus;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private GameObject player;
    private GameObject enemy;

    [SerializeField] private AttackManager attackManager;

    // ステータス表示
    [SerializeField] private StatusController playerStatus;
    [SerializeField] private StatusController enemyStatus;

    [SerializeField] private GameObject enemyImageObject;

    private EnemySetting enemySetting;

    private EntityStatus playerEntityStatus;
    private EntityStatus enemyEntityStatus;

    private BattleParticipantStatus playerBattleStatus;
    private BattleParticipantStatus enemyBattleStatus;
    private int playerStartingHp;
    private int enemyStartingHp;
    
    // 子オブジェクトからの参照用としても使う
    public Flowchart flowchart;

    public void BattleInit()
    {
        // FlowChartから対戦相手のEnemyのGameObjectを取得する
        enemy = flowchart.GetGameObjectVariable("enemy");

        playerEntityStatus = player.GetComponent<EntityStatus>();
        enemyEntityStatus = enemy.GetComponent<EntityStatus>();

        // Profileの名前を使い、戦闘ごとのHP状態を初期化する
        var profileContext = player.GetComponent<PlayerProfileContext>();
        if (profileContext == null || profileContext.Profile == null || profileContext.Profile.Name == null)
        {
            Debug.LogError("PlayerProfile is not initialized before battle starts.", player);
            return;
        }

        playerStartingHp = BattleParticipantStatus.InitialHpForPlayerLevel(playerEntityStatus.lv);
        enemyStartingHp = enemyEntityStatus.hp;
        playerBattleStatus = BattleParticipantStatus.StartPlayerBattle(playerEntityStatus.lv);
        enemyBattleStatus = BattleParticipantStatus.StartEnemyBattle(enemyStartingHp);

        string playerName = profileContext.Profile.Name.Value;
        flowchart.SetStringVariable("_player_name", playerName);
        playerStatus.DisplayStatus(playerName, playerEntityStatus.lv, playerBattleStatus.Hp, playerStartingHp);
        enemyStatus.DisplayStatus(enemyEntityStatus._name, enemyEntityStatus.lv, enemyBattleStatus.Hp, enemyStartingHp);

        // バトルの設定をEnemyから適用する
        enemySetting = enemy.GetComponent<EnemySetting>();
        SetBattleConfigByEnemySetting(enemySetting);

        // Enemyの見た目を設定する
        // これでは動かない
        enemyImageObject.GetComponent<Image>().sprite = enemy.GetComponent<SpriteRenderer>().sprite;
        // 画像のサイズを調整する
        float size = enemySetting.spriteSize;
        enemyImageObject.transform.localScale = new Vector3(size, size, size);

        ToggleBattleModeTo(true);
    }

    public void EndBattle()
    {
        ToggleBattleModeTo(false);
    }

    public void PlayerAttack()
    {
        // 攻撃の入力を受け付ける
        attackManager.DoAttack();
        // -> FlowChartから PlayerTurnEnd() に受け渡し
    }

    public void PlayerTurnEnd()
    {
        bool isCritical = attackManager.IsCritical();
        // ATK ハードコードしてます
        int damage = CalculateDamage(3, isCritical);
        // 攻撃結果の表示用の情報を登録
        flowchart.SetIntegerVariable("damage", (int)damage);
        flowchart.SetBooleanVariable("is_critical", isCritical);

        ApplyDamage(enemyBattleStatus, damage, enemyStatus, enemyStartingHp);
    }

    public void EnemyAttack()
    {
        // ATK ハードコードしてます
        int damage = CalculateDamage(3, false);
        flowchart.SetIntegerVariable("damage", (int)damage);

        ApplyDamage(playerBattleStatus, damage, playerStatus, playerStartingHp);
    }

    int CalculateDamage(float atk, bool isCritical)
    {
        // ATKとクリティカルかどうかでダメージを計算

        // ハードコード中 クリティカル倍率
        float criticalRate = 2.0f;
        // ダメージ計算式 要調整
        float damage = atk * 10;

        // クリティカルの場合はクリティカル倍率を適用
        if (isCritical) {
            damage *= criticalRate;
        }
        return (int)Mathf.Floor(damage);
    }

    private void ApplyDamage(BattleParticipantStatus target, int damage, StatusController statusController, int startingHp)
    {
        bool isDefeated = target.TakeDamage(damage);
        statusController.UpdateHp(target.Hp, startingHp);

        if (isDefeated)
            BattleEndFlag(true);
    }

    private void SetBattleConfigByEnemySetting(EnemySetting enemySetting)
    {
        // Enemyからバトルの設定（主にAttackManager）を適用する
        attackManager.animationCurve = enemySetting.animationCurve;
        attackManager.duration = enemySetting.duration;
    }

    private void BattleEndFlag(bool flag)
    {
        // バトルが終了したことをFlowChartに反映する
        flowchart.SetBooleanVariable("is_battle_ended", flag);
    }

    // 外部から使う機会があればpublicに
    private void ToggleBattleModeTo(bool flag)
    {
        // 通常画面とバトル画面で変更が必要な点を記載
        // 基本的には逆の設定になるはず
        if (flag == true)
        {
            // 通常画面のプレイヤーの当たり判定を無効化
            player.GetComponent<Collider2D>().enabled = false;
        }
        else
        {
            player.GetComponent<Collider2D>().enabled = true;
        }
    }
}
