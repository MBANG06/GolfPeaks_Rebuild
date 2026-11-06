public struct ES2Header
{
	public ES2Keys.Key collectionType;

	public int keyType;

	public int valueType;

	public ES2Settings settings;

	public ES2Header(ES2Keys.Key collectionType, int keyType, int valueType, ES2Settings settings)
	{
		this.collectionType = (ES2Keys.Key)0;
		this.keyType = 0;
		this.valueType = 0;
		this.settings = null;
	}
}
