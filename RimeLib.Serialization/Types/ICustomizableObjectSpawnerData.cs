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
	/// CustomizableObjectSpawnerData, declared in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICustomizableObjectSpawnerData :
		IEntityData
	{
		/// <remarks>
		/// InitData: 'DataContainer' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IDataContainer? InitData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CObjType: 'CString' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Roboto, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string CObjType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'RenderableBlueprint' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IRenderableBlueprint? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneId: 'UInt32' in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		uint LaneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSide: 'Int32' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		int TeamSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameType: 'Int32' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		int GameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'Int32' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		int Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSecondaryLane: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool UseSecondaryLane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
