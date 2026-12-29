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
	/// HeadRelatedImpulseResponse, declared in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IHeadRelatedImpulseResponse :
		IDataContainer
	{
		/// <remarks>
		/// CoefficientsR: 'Vec[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<IVec> CoefficientsR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FastConvolutionIRFile: 'Vec[]' in Beyond, Casablanca, Incom, Kingston, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Incom, Kingston, Roboto.<br/>
		/// </remarks>
		IList<IVec> FastConvolutionIRFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoefficientsL: 'Vec[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<IVec> CoefficientsL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PannerAmplitudeScale: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1.0 in Excalibur.<br/>
		/// </remarks>
		float PannerAmplitudeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
