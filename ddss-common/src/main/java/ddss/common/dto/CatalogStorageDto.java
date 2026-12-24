package ddss.common.dto;

import lombok.Getter;
import lombok.Setter;

/** Wire view of a Storage endpoint (host:port) resolved via Catalog. */
@Getter
@Setter
public class CatalogStorageDto {

    private int id;
    private String about;
    private String ipAddress;
    private short port;

    public CatalogStorageDto() {
    }

    public CatalogStorageDto(int id, String about, String ipAddress, short port) {
        this.id = id;
        this.about = about;
        this.ipAddress = ipAddress;
        this.port = port;
    }

    @Override
    public String toString() {
        return ipAddress + ":" + port;
    }
}
