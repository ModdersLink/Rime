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
	/// VoclCachedValue, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IVoclCachedValue :
		IVoclValue
	{
		/// <summary>
		/// The type of VoclCachedValue.Expression, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x9714cfb4?: '_type_0x9714cfb4' from Dingo.<br/>
		/// I_type_0xb41e6b76?: '_type_0xb41e6b76' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ExpressionUnion(I_type_0x9714cfb4?, I_type_0xb41e6b76?);

		/// <remarks>
		/// Expression: '_type_0x9714cfb4' in Dingo, '_type_0xb41e6b76' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ExpressionUnion Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
