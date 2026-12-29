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
	/// PSDStaticState, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IPSDStaticState
	{
		/// <summary>
		/// The type of PSDStaticState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Beyond, Excalibur, FC26, Kingston, Talladega.<br/>
		/// ushort: 'UInt16' from FC25, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(byte, ushort);

		/// <summary>
		/// The type of PSDStaticState.PSDLayersIndices, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPSDLayersIndexAsset?&gt;: 'PSDLayersIndexAsset[]' from FC25, Glacier, Madden25, Madden26.<br/>
		/// IList&lt;IPSDLayersAssetIndices&gt;: 'PSDLayersAssetIndices[]' from FC26.<br/>
		/// </remarks>
		public union PSDLayersIndicesUnion(IList<IPSDLayersIndexAsset?>, IList<IPSDLayersAssetIndices>);

		/// <remarks>
		/// PSDAssets: 'PSDAsset[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IPSDAsset?> PSDAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapAssets: 'PSDWrapAsset[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IPSDWrapAsset?> WrapAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshComputePSDAssets: 'MeshComputeParameterPSDAsset[]' in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// </remarks>
		IList<IMeshComputeParameterPSDAsset?> MeshComputePSDAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDMaskAssets: 'PSDMaskTuningAsset[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IPSDMaskTuningAsset?> PSDMaskAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapToPSDIndex: 'UInt32[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<uint> WrapToPSDIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Excalibur, FC26, Kingston, Talladega, 'UInt16' in FC25, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelsHandle: 'ChannelGroupHandle' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IChannelGroupHandle ChannelsHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDLayersIndices: 'PSDLayersIndexAsset[]' in FC25, Glacier, Madden25, Madden26, 'PSDLayersAssetIndices[]' in FC26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		PSDLayersIndicesUnion PSDLayersIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDSetting: 'GpuDeformPsdSetting' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IGpuDeformPsdSetting? PSDSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDParameters: 'MeshComputeParameterPSDAsset[]' in FC25, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IMeshComputeParameterPSDAsset?> PSDParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePerSubsetOffsets: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool UsePerSubsetOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDSettingParameters: 'GpuDeformPSDSettingParameters[]' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IGpuDeformPSDSettingParameters> PSDSettingParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDSettings: 'GpuDeformPsdSubsetSetting[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<IGpuDeformPsdSubsetSetting?> PSDSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDSettingSubsetIds: 'Int32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<int> PSDSettingSubsetIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
