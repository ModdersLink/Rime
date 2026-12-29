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
	/// PersonaDataNetState, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IPersonaDataNetState
	{
		/// <summary>
		/// The type of PersonaDataNetState.PersonalityValue, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur.<br/>
		/// ushort: 'UInt16' from Roboto.<br/>
		/// </remarks>
		public union PersonalityValueUnion(uint, ushort);

		/// <remarks>
		/// RivalID: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint RivalID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonalityValue: 'UInt32' in Excalibur, 'UInt16' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 4294967295 in Excalibur, 0 in Roboto.<br/>
		/// </remarks>
		PersonalityValueUnion PersonalityValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CornerSpeedCompensation: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1.0 in Excalibur.<br/>
		/// </remarks>
		float CornerSpeedCompensation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonaSetIndex: 'UInt16' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		ushort PersonaSetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonaValue: 'UInt16' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		ushort PersonaValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
