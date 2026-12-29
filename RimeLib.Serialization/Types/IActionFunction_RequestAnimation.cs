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
	/// ActionFunction_RequestAnimation, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_RequestAnimation :
		IAnimationActionFunction,
		I_type_0x152dd138
	{
		/// <summary>
		/// The type of ActionFunction_RequestAnimation.DurationInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x71f37619: '_type_0x71f37619' from Dingo.<br/>
		/// I_type_0x15d99e10: '_type_0x15d99e10' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union DurationInfoUnion(I_type_0x71f37619, I_type_0x15d99e10);

		/// <remarks>
		/// RequestAnimationMode: 'RequestAnimationMode' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IRequestAnimationMode? RequestAnimationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Glacier.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurationInfo: '_type_0x71f37619' in Dingo, '_type_0x15d99e10' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x23572361: 0.0, _field_0xf6f7aef0: 0.0, _field_0xec51c1ba: 0.0 } in Dingo, { _field_0x83196041: 0.0, _field_0xe2f2e381: 0.0, _field_0x35394248: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		DurationInfoUnion DurationInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0d1a5541: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x0d1a5541
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb94fac73: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xb94fac73
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableCulling: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool DisableCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbb0dec8c: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0xbb0dec8c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2c77944f: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0x2c77944f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
