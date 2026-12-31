namespace RimeLib.Content.Frostbite.Bundles;

public enum ManifestType : uint
{
	
	Dbx = 0xFE1FBEEF,
	Ebx = 0xED1CEDB8,

	// The pre-release BF3 builds write their bundle manifests before the magic obfuscation and
	// before the retail Ebx magic's high nibble, so the value on disk is a raw 0x0D1CEDB8. The
	// header and record layout is otherwise the same as Ebx.
	EbxAlpha = 0x0D1CEDB8,
	
	// this bundlemanifest seems completly dbobject based. probably what they use on backend/avalanche
	Spec = 0x73706563,
	SpecDbx = (Dbx ^ Spec),
	SpecEbx = (Ebx ^ Spec),
	
	Fb2 = 0x7A11F1AB,
	Fb2Dbx = (Dbx ^ Fb2),
	Fb2Ebx = (Ebx ^ Fb2),
	
	// standard bundle manifest used in fb2013+?
	Pecm = 0x7065636D,
	PecmDbx = (Dbx ^ Pecm),
	PecmEbx = (Ebx ^ Pecm),
	
	// either fb2013 type or fb2016 type. same format as pecm
	Pecn = 0x7065636E,
	PecnDbx = (Dbx ^ Pecn),
	PecnEbx = (Ebx ^ Pecn),

	// Battlefield V. same format as pecm
	Arie = 0x61726965,
	ArieDbx = (Dbx ^ Arie),
	ArieEbx = (Ebx ^ Arie),
	
	
	// This is the new Ukpik manifest 2019?
	Owla = 0x6F776C61,
}