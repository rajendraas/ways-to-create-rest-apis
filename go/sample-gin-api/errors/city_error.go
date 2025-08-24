package customerrors

import (
	"errors"
	"net/http"
)

type CityError struct {
	StatusCode int
	Err        error
}

func (c CityError) Error() string {
	return c.Err.Error()
}

func NewCityExistsError() CityError {
	return CityError{
		StatusCode: http.StatusConflict,
		Err:        errors.New("city already exists"),
	}
}

func CityNotFoundError() CityError {
	return CityError{
		StatusCode: http.StatusConflict,
		Err:        errors.New("city not found"),
	}
}
