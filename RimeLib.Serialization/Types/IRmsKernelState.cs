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
	/// RmsKernelState, declared in Beyond, Excalibur, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IRmsKernelState
	{
		/// <remarks>
		/// OutputBlock: 'RmsOutputBlock' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { RootMeanSquares: null, SummedSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, FinalChannelCount: 0, SampleCount: 0 } in Beyond, Excalibur, Kingston, { RootMeanSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, SummedSquares: null, FinalChannelCount: 0, SampleCount: 0 } in Morrison.<br/>
		/// </remarks>
		IRmsOutputBlock OutputBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverflowAccumulationBlock: 'RmsAccumulationBlock' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { SummedSquares: null, SampleCounts: null } in Beyond, Excalibur, Kingston, { SampleCounts: null, SummedSquares: null } in Morrison.<br/>
		/// </remarks>
		IRmsAccumulationBlock OverflowAccumulationBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccumulationBlocks: 'RmsAccumulationBlock[]' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IList<IRmsAccumulationBlock> AccumulationBlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSampleCount: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint BlockSampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
