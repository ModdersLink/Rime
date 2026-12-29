///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// FaceposerTemplateData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IFaceposerTemplateData :
		IAsset
	{
		/// <remarks>
		/// FacePoserEnabled: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef FacePoserEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodDistance: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float LodDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoseLibraryReference: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef FacePoseLibraryReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoseLibrary: 'AntRef[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IAntRef> FacePoseLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoserDofSetName: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string FacePoserDofSetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderExposedValues: 'CString[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<string> ShaderExposedValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
