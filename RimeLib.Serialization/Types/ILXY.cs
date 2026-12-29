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
	/// LXY, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ILXY
	{
		/// <summary>
		/// The type of LXY.Y, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Excalibur, Morrison.<br/>
		/// ushort: 'UInt16' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union YUnion(uint, ushort);

		/// <summary>
		/// The type of LXY.Level, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Excalibur, Morrison.<br/>
		/// byte: 'UInt8' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union LevelUnion(uint, byte);

		/// <summary>
		/// The type of LXY.X, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Excalibur, Morrison.<br/>
		/// ushort: 'UInt16' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union XUnion(uint, ushort);

		/// <remarks>
		/// Y: 'UInt32' in Beyond, Excalibur, Morrison, 'UInt16' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		YUnion Y
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'UInt32' in Beyond, Excalibur, Morrison, 'UInt8' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		LevelUnion Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// X: 'UInt32' in Beyond, Excalibur, Morrison, 'UInt16' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		XUnion X
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// x: 'UInt16' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		ushort x
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// y: 'UInt16' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		ushort y
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
