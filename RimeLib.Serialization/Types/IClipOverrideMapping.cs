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
	/// ClipOverrideMapping, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IClipOverrideMapping
	{
		/// <summary>
		/// The type of ClipOverrideMapping.Controller, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStateClipControllerData?: 'CharacterStateClipControllerData' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IMotionMachineClipControllerData?: 'MotionMachineClipControllerData' from Glacier.<br/>
		/// </remarks>
		public union ControllerUnion(ICharacterStateClipControllerData?, IMotionMachineClipControllerData?);

		/// <remarks>
		/// EnumValue: 'Int32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int EnumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Controller: 'CharacterStateClipControllerData' in Casablanca, Incom, Kingston, Walrus, 'MotionMachineClipControllerData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ControllerUnion Controller
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumGameStateGuid: 'Guid' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		Guid EnumGameStateGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumGameStateAntRef: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef EnumGameStateAntRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
