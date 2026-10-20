// ==========================================
// Conditional Dialogue Trigger Test
// ==========================================


// ---------- 全局变量 ----------
VAR relationship = 3
VAR hasKey = false
VAR playerName = "Player"
VAR testNumber = 2

CONST maxRelationship = 5

EXTERNAL startExploration()

// ---------- 游戏开始 ----------
=== start ===
# speaker: Friend
# expression: normal
这是条件触发测试。
现在你还没有钥匙。

+ [开始探索]
    -> start_exploration

// ---------- 进入探索模式 ----------
=== start_exploration ===
~ startExploration()
-> DONE


// 发现钥匙
=== get_key ===
# speaker: Player
# expression: normal
桌子上好像有什么东西。

+ [拿起来]
    ~ hasKey = true
    # speaker: Player
    # expression: happy
    找到了一把钥匙。

+ [先不拿]
    # speaker: Player
    # expression: normal
    还是先放在这里吧。

- -> start_exploration



// 拿到钥匙之后
=== afterfindkey ===
# speaker: Friend
# expression: happy
你找到钥匙了？

# speaker: Player
# expression: normal
嗯，刚刚在桌子上找到的。

# speaker: Friend
# expression: happy
那我们应该可以继续往前走了。

+ [继续探索]
    -> start_exploration



// 保留给 DialogueManager 测试的 Function
=== function add(x, y) ===
~ return x + y

// branch测试
=== door_locked ===
# speaker: Player
# expression: normal
门锁住了。
看起来需要一把钥匙。

+ [离开]
    -> start_exploration


=== door_unlocked ===
# speaker: Player
# expression: happy
钥匙正好能插进去。
门打开了。

+ [继续]
    -> start_exploration
    
    
    
// 数值条件测试
=== friendly_reply ===
# speaker: Friend
# expression: happy
你人真好！
+ [继续]
    -> start_exploration



=== not_friendly_reply ===
# speaker: Friend 
# expression: normal
干什么....别来烦我
+ [继续]
    -> start_exploration