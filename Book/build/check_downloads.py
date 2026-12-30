#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Check that the public addresses in references/downloads.yml are there, without signing in.

  python3 build/check_downloads.py

Private images cannot be checked this way, and are not.
"""
import json, sys, urllib.error, urllib.request
from pathlib import Path
import yaml

BOOK = Path(__file__).resolve().parent.parent
REGISTRY = "https://ghcr.io"
MANIFESTS = "application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, " \
            "application/vnd.docker.distribution.manifest.list.v2+json, application/vnd.docker.distribution.manifest.v2+json"


def fetch(url, headers=None, method="GET"):
    request = urllib.request.Request(url, headers=headers or {}, method=method)
    with urllib.request.urlopen(request, timeout=30) as response:
        return response.read()


def main():
    data = yaml.safe_load((BOOK / "references" / "downloads.yml").read_text(encoding="utf-8"))
    pinned = yaml.safe_load((BOOK / "build" / "packages.yml").read_text(encoding="utf-8"))
    missing = []
    for package in data["packages"]:
        version = package.get("version") or pinned[package["name"]]
        url = f"https://api.nuget.org/v3-flatcontainer/{package['name'].lower()}/index.json"
        try:
            if version not in json.loads(fetch(url))["versions"]:
                missing.append(f"{package['name']} {version}")
        except urllib.error.URLError as error:
            missing.append(f"{package['name']} {version}: {error}")
    public = [image["address"] for image in data["images"] if not image["private"]]
    tokens = {}
    for address in public:
        repository, tag = address.removeprefix("ghcr.io/").split(":")
        try:
            if repository not in tokens:
                tokens[repository] = json.loads(fetch(f"{REGISTRY}/token?scope=repository:{repository}:pull"))["token"]
            headers = {"Authorization": f"Bearer {tokens[repository]}", "Accept": MANIFESTS}
            fetch(f"{REGISTRY}/v2/{repository}/manifests/{tag}", headers, "HEAD")
        except urllib.error.URLError as error:
            missing.append(f"{address}: {error}")
    for line in missing:
        print("missing:", line)
    print(f"{len(data['packages'])} packages and {len(public)} public images checked, {len(missing)} missing")
    return 1 if missing else 0


if __name__ == "__main__":
    sys.exit(main())
