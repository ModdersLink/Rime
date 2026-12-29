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
	/// HeadRelatedImpulseResponseSetAsset, declared in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IHeadRelatedImpulseResponseSetAsset :
		IAsset
	{
		/// <remarks>
		/// FullBleedSpeakers: 'UInt8[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<byte> FullBleedSpeakers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputDelaysL: 'UInt8[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<byte> InputDelaysL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputDelaysR: 'UInt8[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<byte> InputDelaysR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadRelatedImpulseResponses: 'HeadRelatedImpulseResponse[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<IHeadRelatedImpulseResponse?> HeadRelatedImpulseResponses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transforms: 'VectorBasePanningTransform[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<IVectorBasePanningTransform> Transforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HrirsDirectionAndRadius: 'Vec4[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<IVec4> HrirsDirectionAndRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeakerTriangles: 'SpeakerTriangle[]' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<ISpeakerTriangle> SpeakerTriangles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumChannels: 'UInt32' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		uint NumChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseResponseType: 'ImpulseResponseType' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		ImpulseResponseType ImpulseResponseType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseResponseLength: 'Int32' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 48 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		int ImpulseResponseLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalAmplitude: 'Float32' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		float FinalAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossoverFrequency: 'Float32' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 24000.0 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		float CrossoverFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanLaw: 'PanLaw' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 2 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		PanLaw PanLaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreDelaySamples: 'UInt32' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		uint PreDelaySamples
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInputDelaySamples: 'UInt8' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		byte MaxInputDelaySamples
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseInterpolatedPreDelays: 'Boolean' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Default: true in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		bool UseInterpolatedPreDelays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
