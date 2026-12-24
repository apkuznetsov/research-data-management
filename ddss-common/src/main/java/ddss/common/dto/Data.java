package ddss.common.dto;

import lombok.Getter;
import lombok.Setter;

/** Wire representation of a stored data blob (base64/UTF-8 string payload). */
@Getter
@Setter
public class Data {

    private String bytes;

    public Data() {
    }

    public Data(byte[] bytes) {
        this.bytes = new String(bytes);
    }
}
