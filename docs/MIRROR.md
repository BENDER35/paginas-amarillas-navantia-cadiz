# Espejo bidireccional GitHub ⇄ GitLab (automático)

```
GitHub  (BENDER35/paginas-amarillas-navantia-cadiz)
   │  push a main/tag ──► .github/workflows/mirror-a-gitlab.yml  ──► GitLab
GitLab  (BENDER_5000/paginas-amarillas-navantia-cadiz)
   │  push a main ──► .gitlab-ci.yml (mirror-a-github, necesita GH_MIRROR_TOKEN)
   │               + sondeo cada 10 min .github/workflows/mirror-desde-gitlab.yml (fetch público + push con GITHUB_TOKEN)
   └──────────────────────────────────────────────────────────────────► GitHub
```

## Piezas

| Dirección | Mecanismo | Archivo |
|---|---|---|
| GitHub → GitLab | Push en cada push a `main`/tags `v*` | `.github/workflows/mirror-a-gitlab.yml` |
| GitLab → GitHub | Job de CI en GitLab (con token) | `.gitlab-ci.yml` → `mirror-a-github` |
| GitLab → GitHub | Sondeo (polling) cada 10 min, sin gastar cuota de GitLab CI | `.github/workflows/mirror-desde-gitlab.yml` |
| Manual asistido | Baja de ambos, detecta divergencia, empuja al que va detrás (solo fast-forward) | `scripts/mirror_push.sh` |

**Anti-bucles:** si el destino ya tiene esos commits, el push responde
«Everything up-to-date» y la cadena termina. Solo se espeja en
fast-forward; si GitHub y GitLab divergen, el sondeo falla con un error
claro y hay que resolverlo con un merge local (`scripts/mirror_push.sh` lo detecta también).

## Tokens necesarios (configuración única)

1. **GitHub → GitLab:** secreto de GitHub `GITLAB_MIRROR_TOKEN` =
   PAT de GitLab (gitlab.com → Preferences → Access Tokens) con scopes
   `api` + `write_repository`.
   ```bash
   gh secret set GITLAB_MIRROR_TOKEN --repo BENDER35/paginas-amarillas-navantia-cadiz
   ```
2. **GitLab → GitHub (CI de GitLab):** variable de GitLab `GH_MIRROR_TOKEN` =
   PAT de GitHub (`repo`)… o, si no quieres dar ese token, el **sondeo**
   ya cubre GitLab→GitHub sin él (usa el `GITHUB_TOKEN` automático, con
   `permissions: contents: write`). El job de GitLab, sin variable, avisa y sale con éxito (no rompe el pipeline).
   ```bash
   glab variable set GH_MIRROR_TOKEN --repo BENDER_5000/paginas-amarillas-navantia-cadiz   # opcional
   ```
3. **Pull-mirror nativo de GitLab** (Settings → Repository → Mirroring, «Pull» desde GitHub)
   es la alternativa sin CI para GitHub → GitLab si prefieres no usar el secreto 1.

## Verificar el espejo

```bash
git ls-remote https://github.com/BENDER35/paginas-amarillas-navantia-cadiz.git refs/heads/main
git ls-remote https://gitlab.com/BENDER_5000/paginas-amarillas-navantia-cadiz.git refs/heads/main
# Deben dar el mismo SHA. Y en GitHub: Actions → mirror-desde-gitlab (Run workflow) debe decir «Al dia».
```

## Probar el espejo de verdad (prueba de ida y vuelta)

1. Haz un commit vacío en GitHub: `git commit --allow-empty -m "prueba espejo" && git push origin main`
   → en ~1 min, GitLab debe tener ese mismo SHA (mirror-a-gitlab).
2. Haz otro commit vacío **directamente en GitLab** (web o clon ajeno) y empújalo.
   → en ≤10 min, el sondeo de GitHub Actions debe llevarlo a GitHub (o el job de GitLab CI, si hay `GH_MIRROR_TOKEN`).
3. Comprueba con `git ls-remote` en ambos que los SHA coinciden.
