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
	/// CraniumGameModeConfig, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumGameModeConfig :
		IAsset
	{
		/// <remarks>
		/// MaterialLibraries: 'CraniumMaterialDecalLibrary[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumMaterialDecalLibrary?> MaterialLibraries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ID: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedTags: 'CString[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<string> IncludedTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxUndoRedoHeadsSaved: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 10 in FC25, FC26.<br/>
		/// </remarks>
		uint MaxUndoRedoHeadsSaved
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationExlcusionTags: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> RandomizationExlcusionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedTags: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> ExcludedTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationTags: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> RandomizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedPresetSlots: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> ExcludedPresetSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationFacialLockConfig: 'CraniumRandomizationFacialLockConfig' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { FacialLocks: null } in FC26.<br/>
		/// </remarks>
		ICraniumRandomizationFacialLockConfig RandomizationFacialLockConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
