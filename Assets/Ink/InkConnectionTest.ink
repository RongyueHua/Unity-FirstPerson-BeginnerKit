// ------------------------------------------------------------
// GLOBAL TAG
// ------------------------------------------------------------

# story: Ink Connection Test

// ------------------------------------------------------------
// GLOBAL VARIABLES / CONSTANT
// ------------------------------------------------------------
EXTERNAL startExploration()

VAR relationship = 0
VAR hasKey = false
VAR playerName = "Player"
VAR testNumber = 2

CONST maxRelationship = 5


// ------------------------------------------------------------
// STORY START
// ------------------------------------------------------------
-> intro


// ============================================================
// 1. KNOT / DIVERT / VARIABLES / TAGS
// ============================================================
=== intro ===
# speaker: System
欢迎来到 Ink 测试。
你的名字是 {playerName}。
当前好感度是 {relationship} / {maxRelationship}。
-> basic_choices


// ============================================================
// 2. BASIC CHOICE
// ============================================================
=== basic_choices ===
# speaker: Friend
你终于来了。
* [友好地打招呼]
    # speaker: Player
    你好，好久不见。
    ~ relationship = relationship + 1
    # speaker: Friend
    我也很高兴见到你。
* [保持沉默]
    # speaker: Player
    ……
    # speaker: Friend
    你什么也不想说吗？
- 当前好感度：{relationship}
-> nested_choice

// ============================================================
// 3. NESTED CHOICE
// ============================================================
=== nested_choice ===
# speaker: Friend
你今天为什么来这里？
* [我是来找你的。]
    # speaker: Player
    我是来找你的。
    ** [认真地告诉他]
        # speaker: Player
        我有点担心你。
        ~ relationship = relationship + 1
    ** [开个玩笑]
        # speaker: Player
        因为我太无聊了。
- 好吧，我们继续走吧。
-> conditional_test



// ============================================================
// 4. CONDITIONAL LOGIC
// ============================================================
=== conditional_test ===
# speaker: System
现在测试条件逻辑。
当前好感度：{relationship}
{relationship > 0:
他现在比较信任你。
- else:
他现在还不太信任你。
}
-> bool_test


// ============================================================
// 5. BOOL
// ============================================================
=== bool_test ===
# speaker: System
接下来需要在房间里进行探索。
~ startExploration()
-> DONE


=== after_find_key ===
# speaker: Narrator
桌子上有一把钥匙。
+ {not hasKey} [拿起钥匙]
    ~ hasKey = true
    # speaker: System
    你获得了钥匙。
    -> after_find_key
+ {hasKey} [查看钥匙]
    # speaker: Narrator
    这是一把银色钥匙。
    ~ startExploration()
    ->DONE
    //-> switch_test


// ============================================================
// 6. SWITCH
// ============================================================
=== switch_test ===
# speaker: System
testNumber 的值是 {testNumber}。
{testNumber:
- 1:
    testNumber 是 1。
- 2:
    testNumber 是 2。
- 3:
    testNumber 是 3。
- else:
    testNumber 是其他数字。
}

-> conditional_choice



// ============================================================
// 7. CONDITIONAL CHOICE
// ============================================================

=== conditional_choice ===

VAR optionOne = true
VAR optionTwo = false

# speaker: Friend

下面测试 Conditional Choice。

* {optionOne} [这个选项会出现]
    # speaker: System
    因为 optionOne = true，所以你能看到这个选项。

* {optionTwo} [这个选项不会出现]
    # speaker: System
    如果你看到了这句话，就说明测试出了问题。

- -> temp_test



// ============================================================
// 8. TEMP VARIABLE
// ============================================================

=== temp_test ===

~ temp localNumber = 10

# speaker: System

这是一个 Temporary Variable。

localNumber = {localNumber}

离开这个局部区域以后，不再使用这个变量。

-> function_test



// ============================================================
// 9. FUNCTION / MATH / BUILT-IN FUNCTIONS
// ============================================================

=== function_test ===

# speaker: System

现在测试数学和函数。

5 + 3 = {5 + 3}

add(5, 3) = {add(5,3)}

随机数 RANDOM(1,5)：

{RANDOM(1,5)}

当前 TURNS()：

{TURNS()}

-> stitch_test


=== function add(a,b) ===
~ return a + b



// ============================================================
// 10. STITCH
// ============================================================

=== stitch_test ===

# speaker: System

现在进入 Stitch 测试。

-> stitch_test.room


= room

# speaker: Narrator
# location: room

你进入了房间。

-> stitch_test.window


= window

# speaker: Narrator

你走到了窗边。

窗外正在下雨。

-> tag_test



// ============================================================
// 11. TAG
// ============================================================

=== tag_test ===

# speaker: Friend
# expression: happy
这一句话同时附带了多个 Tag。

-> sticky_choice



// ============================================================
// 12. STICKY CHOICE + FALLBACK CHOICE
// ============================================================

=== sticky_choice ===

# speaker: System

这是最后一个测试。

普通 * Choice 选择以后会消失。

Sticky + Choice 可以重复出现。


* [选择一次性选项]
    这个普通选项选择后会消失。

    -> sticky_choice


+ [选择 Sticky Choice]
    这个选项可以重复选择。

    -> sticky_choice


* [结束测试]
    -> ending


* ->
    没有其他可用选项了。

    -> ending



// ============================================================
// END
// ============================================================

=== ending ===

# speaker: System
# ending: test_complete

Ink 基础功能测试完成。

最终好感度：{relationship}

是否获得钥匙：

{hasKey}

-> END