package customerrors

import (
	"errors"
	"net/http"
)

type RepositoryError struct {
	StatusCode int
	Err        error
}

func (c RepositoryError) Error() string {
	return c.Err.Error()
}

func CreateCityRepositoryError() RepositoryError {
	return RepositoryError{
		StatusCode: http.StatusConflict,
		Err:        errors.New("city already exists"),
	}
}

func UpdateCityRepositoryError() RepositoryError {
	return RepositoryError{
		StatusCode: http.StatusConflict,
		Err:        errors.New("city update failed"),
	}
}

func DeleteCityRepositoryError() RepositoryError {
	return RepositoryError{
		StatusCode: http.StatusConflict,
		Err:        errors.New("city deletion failed"),
	}
}
