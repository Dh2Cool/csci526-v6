import matplotlib.pyplot as plt
import pandas as pd

df = pd.read_csv("data_analytics_csv_files.csv")

df["timestamp"] = pd.to_datetime(df["timestamp"], utc=True)

first_5_sessions = df["sessionID"].unique()[:10]

for index, session_id in enumerate(first_5_sessions):
    sdf = df[df["sessionID"] == session_id].sort_values("timestamp")

    t0 = sdf["timestamp"].iloc[0]
    sdf["t_seconds"] = (sdf["timestamp"] - t0).dt.total_seconds()

    sdf["cum_bullets_fired"] = sdf["bulletsFired"].cumsum()
    sdf["cum_bullets_hit"] = sdf["bulletsHit"].cumsum()
    sdf["cum_clones"] = sdf["clonesSpawned"].cumsum()

    plt.figure(figsize=(8, 4))
    plt.plot(sdf["t_seconds"], sdf["cum_bullets_fired"], marker="o")
    plt.title(f"Cumulative Bullets Fired", fontsize=15)
    plt.xlabel("Time since start (seconds)", fontsize=13)
    plt.ylabel("Cumulative Count", fontsize=13)
    plt.xticks(fontsize=11)
    plt.yticks(fontsize=11)
    plt.tight_layout()
    plt.show()

    plt.figure(figsize=(8, 4))
    plt.plot(sdf["t_seconds"], sdf["cum_bullets_hit"], marker="o")
    plt.title(f"Cumulative Bullets Hit", fontsize=15)
    plt.xlabel("Time since start (seconds)", fontsize=13)
    plt.ylabel("Cumulative Count", fontsize=13)
    plt.xticks(fontsize=11)
    plt.yticks(fontsize=11)
    plt.tight_layout()
    plt.show()

    plt.figure(figsize=(8, 4))
    plt.bar(sdf["t_seconds"], sdf["cum_clones"])
    plt.title(f"Cumulative Clones Spawned", fontsize=15)
    plt.xlabel("Time since start (seconds)", fontsize=13)
    plt.ylabel("Cumulative Count", fontsize=13)
    plt.xticks(fontsize=11)
    plt.yticks(fontsize=11)
    plt.tight_layout()
    plt.show()

    enemy_x_positions = []
    enemy_y_positions = []

    for _, row in sdf.iterrows():
        enemy_x_positions.append(row["enemyX"])
        enemy_y_positions.append(row["enemyY"])

    plt.figure(figsize=(6, 6))
    plt.scatter(enemy_x_positions, enemy_y_positions, alpha=0.7)
    plt.title("Enemy Death Locations")
    plt.xlabel("Enemy X")
    plt.ylabel("Enemy Y")
    plt.axis("equal")
    plt.tight_layout()
    plt.show()

plt.figure(figsize=(7, 7))

for session_id, sdf in df.groupby("sessionID"):
    sdf = sdf.sort_values("timestamp")

    player_x_positions = sdf["playerX"].tolist()
    player_y_positions = sdf["playerY"].tolist()

    plt.scatter(
        player_x_positions,
        player_y_positions,
        alpha=0.6,
        label=f"Session {session_id}"
    )

plt.title("Player Death Locations", fontsize=15)
plt.xlabel("x-coordinates", fontsize=13)
plt.ylabel("y-coordinates", fontsize=13)
plt.xticks(fontsize=11)
plt.yticks(fontsize=11)
plt.axis("equal")

plt.tight_layout()
plt.show()