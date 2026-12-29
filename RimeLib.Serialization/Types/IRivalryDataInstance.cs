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
	/// RivalryDataInstance, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IRivalryDataInstance :
		IAsset
	{
		/// <remarks>
		/// rivalStoryData: 'RivalStoryData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRivalStoryData?> rivalStoryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rivalryStoryName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string rivalryStoryName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rivalryStoryIconIndex: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string rivalryStoryIconIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// boolThreshold: 'RivalryBoolThreshold' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 4 in Excalibur.<br/>
		/// </remarks>
		RivalryBoolThreshold boolThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rivalryStatType: 'RivalryStatType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		RivalryStatType rivalryStatType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// threshold: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// thresholdType: 'RivalryThresholdType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 4 in Excalibur.<br/>
		/// </remarks>
		RivalryThresholdType thresholdType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
