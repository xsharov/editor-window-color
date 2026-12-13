# Editor Window Color

## Git and releases

- Unless the user asks otherwise, commit each completed unit of work separately and push the verified changes to `origin`. Stage only files that belong to the task. Include a short summary and verification notes in each commit body.
- For package changes on `main`, bump the version in `package.json` once per release using semantic versioning. Update both Git installation examples in `README.md` to match the new `vX.Y.Z` tag. Documentation, tests and tooling changes alone do not require a release.
- Run the relevant checks and `git diff --check` before publishing. Record any checks that could not run.
- Create an annotated `vX.Y.Z` tag on the release commit. Push `main` and that tag together with `git push --atomic origin main vX.Y.Z`. Verify that the remote branch and the dereferenced tag point to the release commit. Never force-push or move a published tag.
