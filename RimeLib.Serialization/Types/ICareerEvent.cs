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
	/// CareerEvent, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ICareerEvent :
		IAsset
	{
		/// <remarks>
		/// RawJsonGameFormatRound3: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string RawJsonGameFormatRound3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Courses: 'CourseId[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<CourseId> Courses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawJsonGameFormatRound2: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string RawJsonGameFormatRound2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawJsonGameFormatFinalRound: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string RawJsonGameFormatFinalRound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawJsonGameFormatRound1: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string RawJsonGameFormatRound1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldInfo: 'CareerFieldInfo' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ClubProfessional: 0, Amateur: 0, KornFerry: 0, PGATour: 120 } in Talladega.<br/>
		/// </remarks>
		ICareerFieldInfo FieldInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutInfo: 'CareerEventCutInfo' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { NumPlayersThatEarn: 0, HoleNumber: 0, NumPlayersThatMakeCut: 0 } in Talladega.<br/>
		/// </remarks>
		ICareerEventCutInfo CutInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Points: 'CareerEventPoints' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { EASGRPoints: 0, KornFerryPoints: 0, FexEdCupPoints: 0 } in Talladega.<br/>
		/// </remarks>
		ICareerEventPoints Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventIdentifier: 'TournamentId' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -1 in Talladega.<br/>
		/// </remarks>
		TournamentId EventIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventType: 'CareerTournamentType' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -1 in Talladega.<br/>
		/// </remarks>
		CareerTournamentType EventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prestige: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float Prestige
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
