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
	/// TransformProvider_Blend, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITransformProvider_Blend :
		ITransformProvider
	{
		/// <summary>
		/// The type of TransformProvider_Blend.BlendFactor, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatProvider?: 'FloatProvider' from Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// float: 'Float32' from Contact, DAI, FC25, FC26, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union BlendFactorUnion(IFloatProvider?, float);

		/// <remarks>
		/// BlendFactor: 'FloatProvider' in Beyond, Glacier, Madden25, Madden26, Morrison, 'Float32' in Contact, DAI, FC25, FC26, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison, Blittable | LayoutImmutable in Contact, DAI, FC25, PVZGW2, PVZGW3, Blittable in FC26.<br/>
		/// Default: 0.0 in Contact, DAI, FC26, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		BlendFactorUnion BlendFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformA: 'TransformProvider' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ITransformProvider? TransformA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformB: 'TransformProvider' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ITransformProvider? TransformB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
