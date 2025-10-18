# First AI — Pellet Grabber (Unity ML-Agents)

Projet Unity (Unity 6 — 6000.2.7f2) d’initiation à l’IA avec ML-Agents, inspiré du tutoriel de Jason Builds: « How To Use MACHINE LEARNING In Unity MLAgents Setup & Basic Environment - Pellet Grabber Tutorial ».

- Unity: 6000.2.7f2
- Packages clés:
  - com.unity.ml-agents: 4.0.0 (intégration côté Unity)
  - com.unity.inputsystem: 1.14.2

L’agent principal vit dans `Assets/Scripts/AgentController.cs`. La scène de démo est `Assets/Scenes/SampleScene.unity`.

## Prérequis

- Unity 6 (>= 6000.2.7f2)
- Python 3.10 (Testé avec Python 3.10.11)
- Pip récent

Côté Python, ML-Agents fournit les outils d’entraînement. Vous pouvez travailler dans un environnement virtuel dédié.

## Installation (côté Python)

Sous Windows PowerShell:

```powershell
# 1) Créer un venv (optionnel mais recommandé)
python -m venv .venv
.\.venv\Scripts\Activate.ps1

# 2) Mettre pip à jour
python -m pip install --upgrade pip

# 3) Installer ML-Agents (outil d’entraînement)
pip install mlagents

# Optionnel: outils de visualisation
pip install tensorboard
```

## Lancer l’entraînement

1) Vérifier que le package « ML-Agents » est installé (Window > Package Manager > ML Agents = 4.0.0) — c’est déjà listé dans `Packages/manifest.json`.

```powershell
cd Assets
mlagents-learn --run-id "PelletGrabberRun1" --time-scale=10.0 --force
```

1) Quand la console Python indique « Start training by pressing the Play button in the Unity Editor », cliquez sur Play dans l’éditeur Unity.

Les modèles et résumés TensorBoard seront écrits sous `Assets/results/PelletGrabberRun1/`.

## Visualiser avec TensorBoard

Toujours depuis `Assets/`:

```powershell
tensorboard --logdir=results
```

Ensuite ouvrez l’URL locale affichée (souvent <http://localhost:6006>). Si la commande échoue, vérifiez que `tensorboard` est bien installé dans le même environnement Python que celui utilisé pour `mlagents-learn`.

## Structure utile

- `Assets/Scripts/AgentController.cs` — logique de l’agent ML-Agents.
- `Assets/Scenes/SampleScene.unity` — scène d’exemple.
- `Assets/config/` — fichiers YAML d’entraînement (à créer si vide).
- `Assets/results/` — sorties d’entraînement (TensorBoard, modèles .onnx, checkpoints, etc.).
- `Packages/manifest.json` — liste des packages Unity (ML-Agents 4.0.0 inclus).
- `ProjectSettings/` — réglages du projet (incluant la version d’éditeur).

## Crédits

- Tutoriel: Jason Builds — <https://youtu.be/D0jTowlMROc>
- ML-Agents: <https://github.com/Unity-Technologies/ml-agents>

Bon entraînement !
