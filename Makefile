.PHONY: install build test run

install:
	cmd /c npm install

build:
	cmd /c npm run build

test:
	cmd /c npm test

run:
	cmd /c npm start
