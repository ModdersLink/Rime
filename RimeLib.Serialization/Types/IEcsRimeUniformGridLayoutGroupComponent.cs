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
	/// EcsRimeUniformGridLayoutGroupComponent, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsRimeUniformGridLayoutGroupComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of EcsRimeUniformGridLayoutGroupComponent.RowSizing, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeLayoutSizeData: 'RimeLayoutSizeData' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// IEcsRimeUniformGridAxisSizing: 'EcsRimeUniformGridAxisSizing' from Madden25.<br/>
		/// </remarks>
		public union RowSizingUnion(IRimeLayoutSizeData, IEcsRimeUniformGridAxisSizing);

		/// <summary>
		/// The type of EcsRimeUniformGridLayoutGroupComponent.ColumnSizing, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeLayoutSizeData: 'RimeLayoutSizeData' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// IEcsRimeUniformGridAxisSizing: 'EcsRimeUniformGridAxisSizing' from Madden25.<br/>
		/// </remarks>
		public union ColumnSizingUnion(IRimeLayoutSizeData, IEcsRimeUniformGridAxisSizing);

		/// <remarks>
		/// Padding: 'RimeEdgeSizes' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Right: 0, top: 0, bottom: 0, Left: 0 } in Dingo, { Right: 0, Bottom: 0, Top: 0, Left: 0 } in Dingo_1.0.32.5, { Left: 0, Top: 0, Right: 0, Bottom: 0 } in FC25, FC26, Madden25, { Bottom: 0, Left: 0, Top: 0, Right: 0 } in Glacier.<br/>
		/// </remarks>
		IRimeEdgeSizes Padding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc0823955: 'RimeLayoutSizeData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { SizingMode: 0, Ratio: 1.0, Size: 256.0 } in Dingo.<br/>
		/// </remarks>
		IRimeLayoutSizeData _field_0xc0823955
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbd98d05b: 'EcsRimeUniformGridAxisCount' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Mode: 1, Count: 5, Minimum: 1 } in Dingo.<br/>
		/// </remarks>
		IEcsRimeUniformGridAxisCount _field_0xbd98d05b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5569701b: 'RimeLayoutSizeData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { SizingMode: 0, Ratio: 1.0, Size: 256.0 } in Dingo.<br/>
		/// </remarks>
		IRimeLayoutSizeData _field_0x5569701b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe62c75cb: 'EcsRimeUniformGridAxisCount' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Mode: 1, Count: 5, Minimum: 1 } in Dingo.<br/>
		/// </remarks>
		IEcsRimeUniformGridAxisCount _field_0xe62c75cb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillMode: 'EcsRimeUniformGridFillMode' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		EcsRimeUniformGridFillMode FillMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfcf4a104: 'RimeFlowDirection' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		RimeFlowDirection _field_0xfcf4a104
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd616ccb2: 'EcsRimeUniformGridSpaceDistribution' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Mode: 0 } in Dingo.<br/>
		/// </remarks>
		IEcsRimeUniformGridSpaceDistribution _field_0xd616ccb2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1ff61bd0: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x1ff61bd0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x40a63ca5: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x40a63ca5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xee8a96db: 'EcsRimeUniformGridSpaceDistribution' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Mode: 0 } in Dingo.<br/>
		/// </remarks>
		IEcsRimeUniformGridSpaceDistribution _field_0xee8a96db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0d8d8cbd: 'RimeFlowDirection' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		RimeFlowDirection _field_0x0d8d8cbd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSizing: 'RimeLayoutSizeData' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, 'EcsRimeUniformGridAxisSizing' in Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Ratio: 1.0, SizingMode: 0, Size: 256.0 } in Dingo_1.0.32.5, { Size: 256.0, SizingMode: 0, Ratio: 1.0 } in FC25, Glacier, { Size: -0.0012074973, SizingMode: -1, Ratio: 1.0 } in FC26, { Mode: 0, Value: 64.0 } in Madden25.<br/>
		/// </remarks>
		RowSizingUnion RowSizing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnCount: 'EcsRimeUniformGridAxisCount' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Count: 5, Mode: 1, Minimum: 1 } in Dingo_1.0.32.5, { Minimum: 1, Mode: 1, Count: 5 } in FC25, Glacier, Madden25, { Minimum: 1, Mode: 960288241, Count: 5 } in FC26.<br/>
		/// </remarks>
		IEcsRimeUniformGridAxisCount ColumnCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowCount: 'EcsRimeUniformGridAxisCount' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Count: 5, Mode: 1, Minimum: 1 } in Dingo_1.0.32.5, { Minimum: 1, Mode: 1, Count: 5 } in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IEcsRimeUniformGridAxisCount RowCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnSizing: 'RimeLayoutSizeData' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, 'EcsRimeUniformGridAxisSizing' in Madden25.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Ratio: 1.0, SizingMode: 0, Size: 256.0 } in Dingo_1.0.32.5, { Size: 256.0, SizingMode: 0, Ratio: 1.0 } in FC25, FC26, Glacier, { Mode: 0, Value: 64.0 } in Madden25.<br/>
		/// </remarks>
		ColumnSizingUnion ColumnSizing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowDistribution: 'EcsRimeUniformGridSpaceDistribution' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Mode: 0 } in Dingo_1.0.32.5, FC25, Glacier, Madden25, { Mode: 8153000 } in FC26.<br/>
		/// </remarks>
		IEcsRimeUniformGridSpaceDistribution RowDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnDistribution: 'EcsRimeUniformGridSpaceDistribution' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Mode: 0 } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IEcsRimeUniformGridSpaceDistribution ColumnDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnDirection: 'RimeFlowDirection' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		RimeFlowDirection ColumnDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnSpacing: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5, FC25, Glacier, Madden25, 1.1424786e-38 in FC26.<br/>
		/// </remarks>
		float ColumnSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowDirection: 'RimeFlowDirection' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		RimeFlowDirection RowDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSpacing: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float RowSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
