package ddss.device.api;

import ddss.common.dto.CatalogRecordDto;
import ddss.common.dto.CatalogStorageDto;
import ddss.common.security.RegistrationForm;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpMethod;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;

import java.util.Objects;

import static ddss.device.DdssDeviceProps.*;
import static ddss.common.http.BasicAuth.createHeaders;
import static ddss.device.api.HttpClient.httpClient;

public class CatalogInteractionController {

    public static boolean register(String username, String password, String about,
                                   String ipAddress, short port, boolean isStorage) {

        RegistrationForm regForm = new RegistrationForm(
                username, password, about, ipAddress, port, isStorage);
        HttpEntity<RegistrationForm> request = new HttpEntity<>(regForm);
        ResponseEntity<RegistrationForm> response = httpClient.exchange(
                CAT_REG_URL, HttpMethod.POST, request, RegistrationForm.class);

        return response.getStatusCode() == HttpStatus.CREATED;
    }

    public static int createRecord(String about, String protoScheme,
                                   String username, String password) {

        CatalogRecordDto catRec = new CatalogRecordDto(about, protoScheme);
        HttpEntity<CatalogRecordDto> request = new HttpEntity<>(catRec, createHeaders(username, password));
        ResponseEntity<CatalogRecordDto> response = httpClient
                .exchange(CAT_CREATE_URL, HttpMethod.POST, request, CatalogRecordDto.class);

        return Objects.requireNonNull(response.getBody()).getId();
    }

    public static CatalogRecordDto getRecordById(int id,
                                              String username, String password) {

        HttpEntity<CatalogRecordDto> request = new HttpEntity<>(new CatalogRecordDto(), createHeaders(username, password));
        ResponseEntity<CatalogRecordDto> response = httpClient
                .exchange(CAT_RECORD_URL + "/" + id, HttpMethod.GET, request, CatalogRecordDto.class);

        return response.getBody();
    }

    public static CatalogStorageDto getStorageToUpload(int catalogRecordId, String username, String password) {

        HttpEntity<CatalogStorageDto> request = new HttpEntity<>(new CatalogStorageDto(), createHeaders(username, password));

        ResponseEntity<CatalogStorageDto> response = httpClient
                .exchange(CAT_AVAILABLE_STORAGE_URL + "/" + catalogRecordId,
                        HttpMethod.GET, request, CatalogStorageDto.class);

        return response.getBody();
    }

    public static CatalogStorageDto getStorageToDownload(int catalogRecordId, String username, String password) {

        HttpEntity<CatalogStorageDto> request = new HttpEntity<>(new CatalogStorageDto(), createHeaders(username, password));

        ResponseEntity<CatalogStorageDto> response = httpClient
                .exchange(CAT_STORAGE_TO_DOWNLOAD_URL + "/" + catalogRecordId,
                        HttpMethod.GET, request, CatalogStorageDto.class);

        return response.getBody();
    }
}
