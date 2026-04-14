/**
 * Reads the GitHub push event from the GITHUB_EVENT_JSON env var (injected
 * by the Actions workflow), formats commit + file-change info, then sends
 * notifications to WhatsApp (Meta Cloud API) and/or Discord (incoming webhook).
 *
 * Any destination whose secrets are missing is silently skipped so you can
 * enable them one at a time.
 */

const event = JSON.parse(process.env.GITHUB_EVENT_JSON || "{}");

const repo = event.repository?.full_name ?? "unknown/repo";
const ref = event.ref ?? "";
const branch = ref.replace("refs/heads/", "");
const pusher = event.pusher?.name ?? event.sender?.login ?? "unknown";
const commits = Array.isArray(event.commits) ? event.commits : [];
const compareUrl = event.compare ?? "";

// ─── helpers ────────────────────────────────────────────────────────────────

function cap(arr, max) {
  if (!arr?.length) return { items: [], overflow: 0 };
  return { items: arr.slice(0, max), overflow: Math.max(0, arr.length - max) };
}

function shortSha(c) {
  return (c.id || c.sha || "").slice(0, 7);
}

function firstLine(msg) {
  return (msg || "").split("\n")[0];
}

// ─── WhatsApp (Meta Cloud API) ───────────────────────────────────────────────

async function sendWhatsApp() {
  const token = process.env.WHATSAPP_TOKEN;
  const phoneNumberId = process.env.WHATSAPP_PHONE_NUMBER_ID;
  const to = process.env.WHATSAPP_TO_NUMBER;

  if (!token || !phoneNumberId || !to) {
    console.log("[WhatsApp] Skipped — WHATSAPP_TOKEN / WHATSAPP_PHONE_NUMBER_ID / WHATSAPP_TO_NUMBER not set");
    return;
  }

  const lines = [
    `*New push to ${repo}*`,
    `Branch: \`${branch}\``,
    `Pusher: ${pusher}`,
    `Commits: ${commits.length}`,
    "",
  ];

  const shownCommits = commits.slice(0, 10);
  for (const c of shownCommits) {
    const sha = shortSha(c);
    const msg = firstLine(c.message);
    lines.push(`• ${sha} — ${msg}`);

    const added = cap(c.added, 10);
    const modified = cap(c.modified, 10);
    const removed = cap(c.removed, 10);

    if (added.items.length) {
      lines.push(`  + ${added.items.join(", ")}${added.overflow ? ` … +${added.overflow}` : ""}`);
    }
    if (modified.items.length) {
      lines.push(`  ~ ${modified.items.join(", ")}${modified.overflow ? ` … +${modified.overflow}` : ""}`);
    }
    if (removed.items.length) {
      lines.push(`  - ${removed.items.join(", ")}${removed.overflow ? ` … +${removed.overflow}` : ""}`);
    }
  }

  if (commits.length > 10) {
    lines.push(`… and ${commits.length - 10} more commits`);
  }
  if (compareUrl) lines.push(`\n${compareUrl}`);

  const body = lines.join("\n");

  const res = await fetch(
    `https://graph.facebook.com/v19.0/${phoneNumberId}/messages`,
    {
      method: "POST",
      headers: {
        Authorization: `Bearer ${token}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        messaging_product: "whatsapp",
        to,
        type: "text",
        text: { body },
      }),
    }
  );

  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    console.error("[WhatsApp] Error:", JSON.stringify(data, null, 2));
    process.exitCode = 1;
  } else {
    console.log("[WhatsApp] Message sent — id:", data?.messages?.[0]?.id ?? "?");
  }
}

// ─── Discord (incoming webhook) ──────────────────────────────────────────────

async function sendDiscord() {
  const webhookUrl = process.env.DISCORD_WEBHOOK_URL;
  if (!webhookUrl) {
    console.log("[Discord] Skipped — DISCORD_WEBHOOK_URL not set");
    return;
  }

  // Discord embed field value is capped at 1024 chars.
  function buildFieldValue(c) {
    const lines = [];
    for (const f of (c.added || [])) lines.push(`+ ${f}`);
    for (const f of (c.modified || [])) lines.push(`~ ${f}`);
    for (const f of (c.removed || [])) lines.push(`- ${f}`);
    if (!lines.length) return "*(no file changes listed)*";
    const block = lines.slice(0, 20).join("\n");
    const overflow = lines.length > 20 ? `\n… +${lines.length - 20} more` : "";
    const raw = `\`\`\`diff\n${block}${overflow}\n\`\`\``;
    return raw.length <= 1024 ? raw : raw.slice(0, 1021) + "…";
  }

  const fields = commits.slice(0, 10).map((c) => ({
    name: `\`${shortSha(c)}\` ${firstLine(c.message)}`.slice(0, 256),
    value: buildFieldValue(c),
    inline: false,
  }));

  if (commits.length > 10) {
    fields.push({
      name: "More commits",
      value: `… and ${commits.length - 10} more`,
      inline: false,
    });
  }

  const embed = {
    title: `Push to \`${repo}\` · \`${branch}\``.slice(0, 256),
    url: compareUrl || undefined,
    color: 0x5865f2,
    fields,
    footer: {
      text: `Pushed by ${pusher} · ${commits.length} commit${commits.length !== 1 ? "s" : ""}`,
    },
    timestamp: new Date().toISOString(),
  };

  const res = await fetch(webhookUrl, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ embeds: [embed] }),
  });

  if (!res.ok) {
    const text = await res.text().catch(() => "");
    console.error("[Discord] Error:", res.status, text);
    process.exitCode = 1;
  } else {
    console.log("[Discord] Message sent");
  }
}

// ─── run both in parallel ────────────────────────────────────────────────────

await Promise.all([sendWhatsApp(), sendDiscord()]);
