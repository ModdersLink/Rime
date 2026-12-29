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
	/// IconRequestEntityData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IIconRequestEntityData :
		IEntityData
	{
		/// <remarks>
		/// DebugCaptureData: 'DebugIconCaptureData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { CharacterItem: null, SlotType: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IDebugIconCaptureData DebugCaptureData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCullRegions: 'CString[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<string> DefaultCullRegions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeToSlotMap: 'CharacterTypeToSlotMapping' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ICharacterTypeToSlotMapping? TypeToSlotMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLoadoutSlotMap: 'CharacterDefaultLoadoutSlotMapping' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ICharacterDefaultLoadoutSlotMapping? DefaultLoadoutSlotMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconJerseyNumber: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 88 in Madden25, Madden26.<br/>
		/// </remarks>
		int IconJerseyNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
