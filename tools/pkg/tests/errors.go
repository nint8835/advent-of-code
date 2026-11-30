package tests

import (
	"errors"
)

// ErrAgeIdentityUnset is returned when AOC_AGE_IDENTITY is empty.
var ErrAgeIdentityUnset = errors.New("AOC_AGE_IDENTITY is not set")

// ErrNoSolutionFile is returned when no solution file is found in the day's directory
var ErrNoSolutionFile = errors.New("no solution file found")

// ErrFailedTest is returned when the output does not match the expected output
var ErrFailedTest = errors.New("output does not match expected output")
