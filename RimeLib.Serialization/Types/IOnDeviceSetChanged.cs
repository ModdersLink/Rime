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
	/// OnDeviceSetChanged, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IOnDeviceSetChanged
	{
		/// <summary>
		/// The type of OnDeviceSetChanged.OldScheme, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDeviceSet?: 'DeviceSet' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// IInputDeviceScheme?: 'InputDeviceScheme' from FC25, Madden25.<br/>
		/// </remarks>
		public union OldSchemeUnion(IDeviceSet?, IInputDeviceScheme?);

		/// <summary>
		/// The type of OnDeviceSetChanged.NewScheme, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDeviceSet?: 'DeviceSet' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// IInputDeviceScheme?: 'InputDeviceScheme' from FC25, Madden25.<br/>
		/// </remarks>
		public union NewSchemeUnion(IDeviceSet?, IInputDeviceScheme?);

		/// <remarks>
		/// _field_0x76ed2ab8: 'DeviceSet' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IDeviceSet? _field_0x76ed2ab8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x25518d79: 'DeviceSet' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IDeviceSet? _field_0x25518d79
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'LocalPlayerId' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		LocalPlayerId PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OldScheme: 'DeviceSet' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'InputDeviceScheme' in FC25, Madden25.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		OldSchemeUnion OldScheme
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewScheme: 'DeviceSet' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'InputDeviceScheme' in FC25, Madden25.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		NewSchemeUnion NewScheme
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
