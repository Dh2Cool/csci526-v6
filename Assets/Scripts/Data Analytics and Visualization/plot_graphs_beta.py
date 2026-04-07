import matplotlib.pyplot as plt
import pandas as pd
import numpy as np

df = pd.read_csv("beta_analytics.csv")

df["timestamp"] = pd.to_datetime(df["timestamp"], utc=True)

unique_sessions = df["sessionID"].unique()

level1 = df[df["sceneName"] == "Level1"]

session = level1["sessionID"].unique()[2:3]

for session_id in session:
    sdf = level1[level1["sessionID"] == session_id].sort_values("timestamp").copy()

    t0 = sdf["timestamp"].iloc[0]
    sdf["t_seconds"] = (sdf["timestamp"] - t0).dt.total_seconds()

    sdf["cum_swings"] = sdf["swingsMade"].cumsum()

    plt.figure(figsize=(8, 4))
    plt.plot(sdf["t_seconds"], sdf["cum_swings"], marker="o", color="green")

    plt.title("Cumulative Webs Shot (Level 1)", fontsize=15)
    plt.xlabel("Time since start (seconds)", fontsize=13)
    plt.ylabel("Webs Shot", fontsize=13)

    plt.xticks(fontsize=11)
    plt.yticks(fontsize=11)
    plt.tight_layout()
    plt.show()


level1 = df[df["sceneName"] == "Level1 1"]

for session_id, sdf in level1.groupby("sessionID"):
    sdf = sdf.sort_values("timestamp").dropna(subset=["enemyX", "enemyY"])

    enemy_x_positions = sdf["enemyX"].tolist()
    enemy_y_positions = sdf["enemyY"].tolist()

    plt.scatter(
        enemy_x_positions,
        enemy_y_positions,
        alpha=0.6,
        label=f"Session {session_id}"
    )

plt.title("Enemy Death Locations (Level 1)", fontsize=15)
plt.xlabel("x-coordinates", fontsize=13)
plt.ylabel("y-coordinates", fontsize=13)
plt.xticks(fontsize=11)
plt.yticks(fontsize=11)
plt.tight_layout()
plt.show()

level2 = df[df["sceneName"] == "Level2"]
session = level2["sessionID"].unique()[2:3]

for session_id in session:
    sdf = level2[level2["sessionID"] == session_id].sort_values("timestamp")

    t0 = sdf["timestamp"].iloc[0]
    sdf["t_seconds"] = (sdf["timestamp"] - t0).dt.total_seconds()
    sdf["cum_wrecking_ball_hits"] = sdf["wreckingBallHits"].cumsum()

    plt.figure(figsize=(8, 4))
    plt.plot(sdf["t_seconds"], sdf["cum_wrecking_ball_hits"], marker="o")
    plt.title(f"Cumulative Wrecking Ball Hits (Level 2)", fontsize=15)
    plt.xlabel("Time since start (seconds)", fontsize=13)
    plt.ylabel("Cumulative Hits", fontsize=13)
    plt.xticks(fontsize=11)
    plt.yticks(fontsize=11)
    plt.tight_layout()
    plt.show()

level2 = df[df["sceneName"] == "Level2"]
session = level2["sessionID"].unique()[7:8]

for session_id in session:
    sdf = level2[level2["sessionID"] == session_id].sort_values("timestamp").copy()

    total_ice = sdf["iceTouches"].sum()
    total_sand = sdf["sandTouches"].sum()

    labels = ["Ice Touches", "Sand Touches"]
    sizes = [total_ice, total_sand]

    def autopct_format(values):
        def inner(pct):
            total = sum(values)
            val = int(round(pct * total / 100.0))
            return f"{pct:.2f}%\n({val})"
        return inner

    plt.figure(figsize=(6, 6))
    plt.pie(
        sizes,
        labels=labels,
        autopct=autopct_format(sizes),
        startangle=90,
        wedgeprops={'edgecolor': 'white', 'linewidth': 1}
    )
    plt.title("Surface Contact Distribution (Level 2)", fontsize=15)

    plt.tight_layout()
    plt.show()

df_0303 = df[df["timestamp"].dt.date == pd.to_datetime("2026-03-03").date()]

unique_sessions_0303 = df_0303["sessionID"].unique()

print(df_0303)

def classify_death(y):
    if 10 < y < 13:
        return "Trap Death"
    else:
        return "Enemy Death"
df_0303 = df_0303.dropna(subset=["playerY"])
df_0303["deathType"] = df_0303["playerY"].apply(classify_death)

death_counts = df_0303["deathType"].value_counts()

def autopct_with_count(pct, allvals):
    absolute = int(round(pct/100.*sum(allvals)))
    return f"{pct:.1f}%\n({absolute})"

plt.figure(figsize=(6, 6))
plt.pie(
    death_counts,
    labels=death_counts.index,
    autopct=lambda pct: autopct_with_count(pct, death_counts),
    startangle=90,
    wedgeprops={'edgecolor': 'white', 'linewidth': 1}
)
plt.title("Player Death Types (03/03)", fontsize=15)
plt.tight_layout()
plt.show()

df_0324 = df[df["timestamp"].dt.date == pd.to_datetime("2026-03-24").date()]
print(df_0324)

df_0324 = df_0324.dropna(subset=["clonesSpawned"])

unique_sessions = df_0324["sessionID"].unique()

box_data = [df_0324[df_0324["sessionID"] == sid]["clonesSpawned"] for sid in unique_sessions]

x_labels = [str(i+1) for i in range(len(unique_sessions))]

plt.figure(figsize=(15, 6))
bp = plt.boxplot(
    box_data,
    labels=x_labels,
    patch_artist=True,
    medianprops=dict(visible=False),
    boxprops=dict(facecolor='lightblue', color='blue', linewidth=1),
    whiskerprops=dict(color='blue', linewidth=1),
    capprops=dict(color='blue', linewidth=1),
    flierprops=dict(marker='o', markerfacecolor='orange', markersize=6, linestyle='none', markeredgecolor='k')
)

for i, data in enumerate(box_data):
    if len(data) > 0:
        mean_val = np.mean(data)
        plt.plot(i + 1, mean_val, marker='o', color='black')

plt.title("Distribution of Clones Spawned per Session (03/24)", fontsize=15)
plt.xlabel("Session", fontsize=10)
plt.ylabel("Number of Clones Spawned", fontsize=10)
plt.xticks(fontsize=8, rotation=90)
plt.grid(True, alpha=0.3)
plt.tight_layout()
plt.show()

df_0331 = df[df["timestamp"].dt.date == pd.to_datetime("2026-03-31").date()]

df_0331 = df_0331[(df_0331["playerY"] > 10)]

plt.scatter(df_0331["playerX"], df_0331["playerY"], c="red", alpha=0.6, edgecolor="k")
plt.title("Player Death Locations (03/31)", fontsize=15)
plt.xlabel("X Position", fontsize=13)
plt.ylabel("Y Position", fontsize=13)
plt.ylim(0, df_0331["playerY"].max() + 2) 
plt.grid(True, alpha=0.3)
plt.tight_layout()
plt.show()

df_0331 = df[df["timestamp"].dt.date == pd.to_datetime("2026-03-31").date()]

sessions = df_0331["sessionID"].unique()[0:1]

for session_id in sessions:
    sdf = df_0331[df_0331["sessionID"] == session_id].sort_values("timestamp").copy()
    
    t0 = sdf["timestamp"].iloc[0]
    sdf["t_seconds"] = (sdf["timestamp"] - t0).dt.total_seconds()
    
    sdf["cumulative_clones"] = sdf["clonesSpawned"].cumsum()
    
    plt.figure(figsize=(8, 4))
    plt.plot(sdf["t_seconds"], sdf["cumulative_clones"], marker="o", label=f"Session {session_id}")
    
    plt.title(f"Cumulative Clones Spawned", fontsize=15)
    plt.xlabel("Time since start (seconds)", fontsize=13)
    plt.ylabel("Clones Spawned", fontsize=13)
    plt.xticks(fontsize=11)
    plt.yticks(fontsize=11)
    plt.grid(True, alpha=0.3)
    plt.tight_layout()
    plt.show()

df_0406 = df[df["timestamp"].dt.date == pd.to_datetime("2026-04-06").date()]

rename_dict = {
    "Level1 1": "Level 1",
    "t1-movement": "Tutorial - movement",
    "Tutorial 3 collectibles": "Tutorial - collectibles"
}

df_0406["sceneName"] = df_0406["sceneName"].replace(rename_dict)

df_0406 = df_0406[~df_0406["sceneName"].isin(["Level2", "T4 Old", "Level1"])]

scene_counts = df_0406["sceneName"].value_counts()

plt.figure(figsize=(7,7))
def autopct_format(pct, allvals):
    absolute = int(round(pct/100.*sum(allvals)))
    return f"{pct:.1f}%\n({absolute})"

plt.pie(scene_counts, labels=scene_counts.index, autopct=lambda pct: autopct_format(pct, scene_counts),
        startangle=90, colors=plt.cm.tab20.colors)
plt.title("Distribution of Scenes", fontsize=15)
plt.tight_layout()
plt.show()