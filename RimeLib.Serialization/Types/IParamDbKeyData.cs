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
	/// ParamDbKeyData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IParamDbKeyData
	{
		/// <summary>
		/// The type of ParamDbKeyData.Data, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec4: 'Vec4' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IU128: 'U128' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union DataUnion(IVec4, IU128);

		/// <remarks>
		/// Data: 'Vec4' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'U128' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Beyond, Excalibur, Morrison, Talladega, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Kingston.<br/>
		/// </remarks>
		DataUnion Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
